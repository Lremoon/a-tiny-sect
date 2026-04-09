using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YooAsset;

namespace TinySect.Resources
{
    /// <summary>
    /// 资源管理器 - 基于 YooAsset 的资源管理系统
    /// 提供资源的加载、下载、热更新等功能
    /// </summary>
    public static class ResourceManager
    {
        private static bool _initialized;
        private static ResourceConfig _config;
        private static ResourcePackage _package;
        private static List<ResourceHandle> _activeHandles = new List<ResourceHandle>();

        /// <summary>
        /// 是否已初始化
        /// </summary>
        public static bool IsInitialized => _initialized;

        /// <summary>
        /// 当前使用的资源包
        /// </summary>
        public static ResourcePackage Package => _package;

        /// <summary>
        /// 当前配置
        /// </summary>
        public static ResourceConfig Config => _config;

#if UNITY_EDITOR
        /// <summary>
        /// 编辑器模式 - 强制使用本地资源（用于开发测试）
        /// </summary>
        public static bool ForceLocalMode { get; set; }
#endif

        /// <summary>
        /// 初始化资源管理系统
        /// </summary>
        /// <param name="config">资源配置，为 null 时使用默认配置</param>
        public static void Initialize(ResourceConfig config = null)
        {
            if (_initialized)
            {
                Debug.LogWarning("[ResourceManager] Already initialized");
                return;
            }

            _config = config ?? ResourceConfig.GetDefaultConfig();

            // 初始化 YooAsset
            YooAssets.Initialize();

            // 获取或创建资源包
            _package = YooAssets.GetPackage(_config.packageName);
            if (_package == null)
            {
                _package = YooAssets.CreatePackage(_config.packageName);
            }
            YooAssets.SetDefaultPackage(_package);

            // 初始化资源包
            var initOperation = InitializePackage(_package, _config);
            initOperation.Completed += op =>
            {
                if (op.Status == EOperationStatus.Succeed)
                {
                    Debug.Log($"[ResourceManager] Package initialized. Requesting version and manifest...");

                    // 请求资源版本
                    var versionOp = _package.RequestPackageVersionAsync();
                    versionOp.Completed += vOp =>
                    {
                        if (vOp.Status == EOperationStatus.Succeed)
                        {
                            string version = versionOp.PackageVersion;
                            // 更新资源清单
                            var manifestOp = _package.UpdatePackageManifestAsync(version);
                            manifestOp.Completed += mOp =>
                            {
                                if (mOp.Status == EOperationStatus.Succeed)
                                {
                                    _initialized = true;
                                    Debug.Log($"[ResourceManager] Initialized successfully. Package: {_config.packageName}, Version: {version}");
                                }
                                else
                                {
                                    Debug.LogError($"[ResourceManager] Failed to update manifest: {mOp.Error}");
                                }
                            };
                        }
                        else
                        {
                            Debug.LogError($"[ResourceManager] Failed to request package version: {vOp.Error}");
                        }
                    };
                }
                else
                {
                    Debug.LogError($"[ResourceManager] Failed to initialize package: {op.Error}");
                }
            };
        }

        private static InitializationOperation InitializePackage(ResourcePackage package, ResourceConfig config)
        {
#if UNITY_EDITOR
            // 编辑器模式：模拟构建，直接读取 Assets 目录资源
            if (config.useLocalBuildInEditor || ForceLocalMode)
            {
                var buildResult = EditorSimulateModeHelper.SimulateBuild(config.packageName);
                var initParameters = new EditorSimulateModeParameters();
                initParameters.EditorFileSystemParameters = FileSystemParameters.CreateDefaultEditorFileSystemParameters(buildResult.PackageRootDirectory);
                return package.InitializeAsync(initParameters);
            }
#endif

            // 运行时模式：单机模式（从 StreamingAssets 加载）
            var parameters = new OfflinePlayModeParameters();
            parameters.BuildinFileSystemParameters = FileSystemParameters.CreateDefaultBuildinFileSystemParameters();
            return package.InitializeAsync(parameters);
        }

        /// <summary>
        /// 初始化为联机模式（支持热更新）
        /// 注意：需要在 ResourceConfig 中配置服务器地址
        /// </summary>
        public static void InitializeWithHostMode(ResourceConfig config = null, Action<bool> onComplete = null)
        {
            if (_initialized)
            {
                Debug.LogWarning("[ResourceManager] Already initialized");
                onComplete?.Invoke(true);
                return;
            }

            _config = config ?? ResourceConfig.GetDefaultConfig();

            YooAssets.Initialize();

            _package = YooAssets.GetPackage(_config.packageName);
            if (_package == null)
            {
                _package = YooAssets.CreatePackage(_config.packageName);
            }
            YooAssets.SetDefaultPackage(_package);

            // 使用单机模式作为回退
            var parameters = new OfflinePlayModeParameters();
            var initOperation = _package.InitializeAsync(parameters);
            initOperation.Completed += op =>
            {
                if (op.Status == EOperationStatus.Succeed)
                {
                    _initialized = true;
                    Debug.Log($"[ResourceManager] Initialized with Offline mode. Package: {_config.packageName}");
                    Debug.Log("[ResourceManager] For hot updates, configure YooAsset HostPlayMode manually.");
                    onComplete?.Invoke(true);
                }
                else
                {
                    Debug.LogError($"[ResourceManager] Failed to initialize: {op.Error}");
                    onComplete?.Invoke(false);
                }
            };
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="path">资源路径</param>
        /// <returns>资源句柄</returns>
        public static ResourceHandle LoadAssetAsync<T>(string path) where T : UnityEngine.Object
        {
            if (!_initialized || _package == null)
            {
                Debug.LogWarning("[ResourceManager] Not initialized");
                return new ResourceHandle("ResourceManager not initialized");
            }

            if (string.IsNullOrEmpty(path))
            {
                return new ResourceHandle("Path is null or empty");
            }

            try
            {
                var yooHandle = _package.LoadAssetAsync<T>(path);
                var handle = new ResourceHandle(yooHandle);
                _activeHandles.Add(handle);
                return handle;
            }
            catch (Exception e)
            {
                Debug.LogError($"[ResourceManager] Failed to load asset: {path}, error: {e.Message}");
                return new ResourceHandle($"Failed to load asset: {e.Message}");
            }
        }

        /// <summary>
        /// 同步加载资源
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="path">资源路径</param>
        /// <returns>资源句柄</returns>
        public static ResourceHandle LoadAssetSync<T>(string path) where T : UnityEngine.Object
        {
            if (!_initialized || _package == null)
            {
                Debug.LogWarning("[ResourceManager] Not initialized");
                return new ResourceHandle("ResourceManager not initialized");
            }

            if (string.IsNullOrEmpty(path))
            {
                return new ResourceHandle("Path is null or empty");
            }

            try
            {
                var yooHandle = _package.LoadAssetSync<T>(path);
                var handle = new ResourceHandle(yooHandle);
                _activeHandles.Add(handle);
                return handle;
            }
            catch (Exception e)
            {
                Debug.LogError($"[ResourceManager] Failed to load asset: {path}, error: {e.Message}");
                return new ResourceHandle($"Failed to load asset: {e.Message}");
            }
        }

        /// <summary>
        /// 检查资源更新
        /// </summary>
        /// <returns>更新检查句柄</returns>
        public static UpdateCheckHandle CheckUpdate()
        {
            if (!_initialized || _package == null)
            {
                return new UpdateCheckHandle("ResourceManager not initialized");
            }

            return new UpdateCheckHandle(_package);
        }

        /// <summary>
        /// 创建下载器（从更新检查结果）
        /// </summary>
        public static DownloadHandle CreateDownloader(UpdateCheckResult checkResult)
        {
            if (checkResult?.Downloader == null)
            {
                return new DownloadHandle("No downloader available");
            }

            return new DownloadHandle(checkResult.Downloader);
        }

        /// <summary>
        /// 创建默认下载器（下载所有需要更新的资源）
        /// </summary>
        public static DownloadHandle CreateDefaultDownloader(int maxDownloadCount = int.MaxValue, int maxRetryCount = 3)
        {
            if (!_initialized || _package == null)
            {
                return new DownloadHandle("ResourceManager not initialized");
            }

            var downloader = _package.CreateResourceDownloader(maxDownloadCount, maxRetryCount);
            return new DownloadHandle(downloader);
        }

        /// <summary>
        /// 清理未使用的缓存文件
        /// </summary>
        public static void ClearUnusedCache()
        {
            if (!_initialized || _package == null)
            {
                Debug.LogWarning("[ResourceManager] Not initialized");
                return;
            }

            var operation = _package.ClearCacheFilesAsync(EFileClearMode.ClearUnusedBundleFiles, null);
            operation.Completed += op =>
            {
                Debug.Log($"[ResourceManager] Cache cleared. Status: {op.Status}");
            };
        }

        /// <summary>
        /// 获取缓存大小
        /// </summary>
        public static long GetCacheSize()
        {
            if (_package == null) return 0;
            // YooAsset 没有直接获取缓存大小的 API，需要通过其他方式实现
            return 0;
        }

        /// <summary>
        /// 清理资源（卸载未使用的资源）
        /// </summary>
        public static void Cleanup()
        {
            if (!_initialized)
            {
                Debug.LogWarning("[ResourceManager] Not initialized");
                return;
            }

            // 移除已完成的句柄
            _activeHandles.RemoveAll(h => h.IsDone);

            // 强制 GC（使用全局 UnityEngine 命名空间）
            global::UnityEngine.Resources.UnloadUnusedAssets();
            GC.Collect();

            Debug.Log("[ResourceManager] Cleanup completed");
        }

        /// <summary>
        /// 销毁资源管理系统
        /// </summary>
        public static void Destroy()
        {
            if (!_initialized) return;

            // 释放所有活动句柄
            foreach (var handle in _activeHandles)
            {
                handle.Release();
            }
            _activeHandles.Clear();

            // 销毁资源包
            if (_package != null)
            {
                _package = null;
            }

            YooAssets.Destroy();
            _initialized = false;
            Debug.Log("[ResourceManager] Destroyed");
        }

        /// <summary>
        /// 更新所有活动句柄（由 MonoBehaviour 调用）
        /// </summary>
        public static void Update()
        {
            for (int i = _activeHandles.Count - 1; i >= 0; i--)
            {
                var handle = _activeHandles[i];
                handle.Update();
            }
        }
    }
}
