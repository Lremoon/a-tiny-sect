using System;
using UnityEngine;
using YooAsset;

namespace TinySect.Resources
{
    /// <summary>
    /// 更新检查结果
    /// </summary>
    public class UpdateCheckResult
    {
        /// <summary>
        /// 是否需要更新
        /// </summary>
        public bool NeedUpdate { get; set; }

        /// <summary>
        /// 需要下载的文件总数
        /// </summary>
        public int TotalDownloadCount { get; set; }

        /// <summary>
        /// 需要下载的总字节数
        /// </summary>
        public long TotalDownloadBytes { get; set; }

        /// <summary>
        /// 当前资源版本
        /// </summary>
        public string CurrentVersion { get; set; }

        /// <summary>
        /// 最新资源版本
        /// </summary>
        public string LatestVersion { get; set; }

        /// <summary>
        /// 下载器（用于后续下载）
        /// </summary>
        public ResourceDownloaderOperation Downloader { get; set; }
    }

    /// <summary>
    /// 更新检查句柄，封装 YooAsset 的版本检查操作
    /// </summary>
    public class UpdateCheckHandle
    {
        private RequestPackageVersionOperation _versionOperation;
        private UpdatePackageManifestOperation _manifestOperation;
        private string _error;

        private Action<UpdateCheckResult> _onComplete;
        private Action<float> _onProgress;

        private ResourcePackage _package;
        private UpdateCheckResult _result;
        private int _step = 0; // 0: not started, 1: version request, 2: manifest update, 3: done

        /// <summary>
        /// 是否检查完成
        /// </summary>
        public bool IsDone { get; private set; }

        /// <summary>
        /// 检查进度 (0-1)
        /// </summary>
        public float Progress { get; private set; }

        /// <summary>
        /// 错误信息，无错误时为 null
        /// </summary>
        public string Error => _error;

        /// <summary>
        /// 检查结果
        /// </summary>
        public UpdateCheckResult Result => _result;

        /// <summary>
        /// 创建一个错误的句柄
        /// </summary>
        internal UpdateCheckHandle(string error)
        {
            _error = error;
            IsDone = true;
            Progress = 1f;
        }

        /// <summary>
        /// 创建一个更新检查句柄
        /// </summary>
        internal UpdateCheckHandle(ResourcePackage package)
        {
            _package = package;
            IsDone = false;
            Progress = 0f;
        }

        /// <summary>
        /// 设置进度回调
        /// </summary>
        public UpdateCheckHandle OnProgress(Action<float> callback)
        {
            _onProgress = callback;
            return this;
        }

        /// <summary>
        /// 设置完成回调
        /// </summary>
        public UpdateCheckHandle OnComplete(Action<UpdateCheckResult> callback)
        {
            _onComplete = callback;
            return this;
        }

        /// <summary>
        /// 开始检查更新
        /// </summary>
        public void Start()
        {
            if (_package == null)
            {
                _error = "Package is null";
                IsDone = true;
                _onComplete?.Invoke(null);
                return;
            }

            // 步骤1: 请求最新版本号
            _step = 1;
            _versionOperation = _package.RequestPackageVersionAsync();
            Progress = 0.1f;
            _onProgress?.Invoke(Progress);
        }

        /// <summary>
        /// 更新检查状态（每帧调用）
        /// </summary>
        public void Update()
        {
            if (IsDone)
                return;

            switch (_step)
            {
                case 1: // 等待版本号请求完成
                    if (_versionOperation.IsDone)
                    {
                        if (_versionOperation.Status != EOperationStatus.Succeed)
                        {
                            _error = $"Request version failed: {_versionOperation.Error}";
                            IsDone = true;
                            _onComplete?.Invoke(null);
                            return;
                        }

                        Progress = 0.3f;
                        _onProgress?.Invoke(Progress);

                        // 步骤2: 更新清单
                        _step = 2;
                        string version = _versionOperation.PackageVersion;
                        _manifestOperation = _package.UpdatePackageManifestAsync(version);
                    }
                    break;

                case 2: // 等待清单更新完成
                    Progress = 0.3f + _manifestOperation.Progress * 0.5f;
                    _onProgress?.Invoke(Progress);

                    if (_manifestOperation.IsDone)
                    {
                        if (_manifestOperation.Status != EOperationStatus.Succeed)
                        {
                            _error = $"Update manifest failed: {_manifestOperation.Error}";
                            IsDone = true;
                            _onComplete?.Invoke(null);
                            return;
                        }

                        // 步骤3: 创建下载器检查是否有需要下载的资源
                        var downloader = _package.CreateResourceDownloader(int.MaxValue, int.MaxValue);

                        _result = new UpdateCheckResult
                        {
                            NeedUpdate = downloader.TotalDownloadCount > 0,
                            TotalDownloadCount = downloader.TotalDownloadCount,
                            TotalDownloadBytes = downloader.TotalDownloadBytes,
                            CurrentVersion = _package.GetPackageVersion(),
                            LatestVersion = _versionOperation?.PackageVersion ?? _package.GetPackageVersion(),
                            Downloader = downloader
                        };

                        Progress = 1f;
                        IsDone = true;
                        _step = 3;
                        _onProgress?.Invoke(Progress);
                        _onComplete?.Invoke(_result);
                    }
                    break;
            }
        }

        /// <summary>
        /// 取消检查
        /// </summary>
        public void Cancel()
        {
            if (IsDone) return;
            IsDone = true;
            _error = "Cancelled";
        }
    }
}
