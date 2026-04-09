using System;
using UnityEngine;
using YooAsset;

namespace TinySect.Resources
{
    /// <summary>
    /// 资源加载句柄，封装 YooAsset 的资源加载操作
    /// </summary>
    public class ResourceHandle
    {
        private AssetHandle _yooHandle;
        private string _error;

        /// <summary>
        /// 是否加载完成
        /// </summary>
        public bool IsDone { get; private set; }

        /// <summary>
        /// 加载进度 (0-1)
        /// </summary>
        public float Progress { get; private set; }

        /// <summary>
        /// 错误信息，无错误时为 null
        /// </summary>
        public string Error => _error;

        /// <summary>
        /// 加载的资源对象
        /// </summary>
        public UnityEngine.Object Asset { get; private set; }

        /// <summary>
        /// 创建一个错误的句柄
        /// </summary>
        internal ResourceHandle(string error)
        {
            _error = error;
            IsDone = true;
            Progress = 1f;
            Asset = null;
        }

        /// <summary>
        /// 创建一个 YooAsset 包装句柄
        /// </summary>
        internal ResourceHandle(AssetHandle yooHandle)
        {
            _yooHandle = yooHandle;
            IsDone = false;
            Progress = 0f;
        }

        /// <summary>
        /// 更新加载状态（每帧调用）
        /// </summary>
        internal void Update()
        {
            if (_yooHandle == null || IsDone)
                return;

            IsDone = _yooHandle.IsDone;
            Progress = _yooHandle.Progress;

            if (IsDone)
            {
                if (_yooHandle.Status == EOperationStatus.Succeed)
                {
                    Asset = _yooHandle.AssetObject as UnityEngine.Object;
                    _error = null;
                }
                else
                {
                    _error = _yooHandle.LastError;
                    Asset = null;
                }
            }
        }

        /// <summary>
        /// 获取加载的资源
        /// </summary>
        public T GetAsset<T>() where T : UnityEngine.Object
        {
            return Asset as T;
        }

        /// <summary>
        /// 获取加载的 GameObject 并实例化
        /// </summary>
        public GameObject Instantiate(Transform parent = null)
        {
            if (_yooHandle != null && _yooHandle.AssetObject is GameObject)
            {
                return _yooHandle.InstantiateSync(parent);
            }
            return null;
        }

        /// <summary>
        /// 异步实例化
        /// </summary>
        public void InstantiateAsync(Action<GameObject> callback, Transform parent = null)
        {
            if (_yooHandle != null && _yooHandle.AssetObject is GameObject)
            {
                var handle = _yooHandle.InstantiateAsync(parent);
                handle.Completed += h =>
                {
                    if (h.Status == EOperationStatus.Succeed)
                    {
                        // h is InstantiateOperation which has Result property
                        var go = ((InstantiateOperation)h).Result;
                        callback?.Invoke(go);
                    }
                    else
                    {
                        Debug.LogError($"[ResourceHandle] Failed to instantiate: {h.Error}");
                        callback?.Invoke(null);
                    }
                };
            }
            else
            {
                callback?.Invoke(null);
            }
        }

        /// <summary>
        /// 释放资源句柄
        /// </summary>
        public void Release()
        {
            if (_yooHandle != null)
            {
                _yooHandle.Release();
                _yooHandle = null;
            }
            Asset = null;
            IsDone = true;
        }
    }
}
