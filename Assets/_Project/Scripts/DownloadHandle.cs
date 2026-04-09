using System;
using UnityEngine;
using YooAsset;

namespace TinySect.Resources
{
    /// <summary>
    /// 下载进度回调
    /// </summary>
    public delegate void DownloadProgressCallback(int totalCount, int currentCount, long totalBytes, long currentBytes);

    /// <summary>
    /// 下载错误回调
    /// </summary>
    public delegate void DownloadErrorCallback(string fileName, string error);

    /// <summary>
    /// 资源下载句柄，封装 YooAsset 的下载操作
    /// </summary>
    public class DownloadHandle
    {
        private ResourceDownloaderOperation _downloader;
        private string _error;

        private DownloadProgressCallback _onProgress;
        private DownloadErrorCallback _onError;
        private Action<bool> _onComplete;

        /// <summary>
        /// 是否下载完成
        /// </summary>
        public bool IsDone { get; private set; }

        /// <summary>
        /// 下载进度 (0-1)
        /// </summary>
        public float Progress { get; private set; }

        /// <summary>
        /// 错误信息，无错误时为 null
        /// </summary>
        public string Error => _error;

        /// <summary>
        /// 下载的文件总数
        /// </summary>
        public int TotalDownloadCount { get; private set; }

        /// <summary>
        /// 当前已下载的文件数
        /// </summary>
        public int CurrentDownloadCount { get; private set; }

        /// <summary>
        /// 下载的总字节数
        /// </summary>
        public long TotalDownloadBytes { get; private set; }

        /// <summary>
        /// 当前已下载的字节数
        /// </summary>
        public long CurrentDownloadBytes { get; private set; }

        /// <summary>
        /// 创建一个错误的句柄
        /// </summary>
        internal DownloadHandle(string error)
        {
            _error = error;
            IsDone = true;
            Progress = 1f;
        }

        /// <summary>
        /// 创建一个下载句柄
        /// </summary>
        internal DownloadHandle(ResourceDownloaderOperation downloader)
        {
            _downloader = downloader;
            IsDone = false;
            Progress = 0f;
            TotalDownloadCount = downloader.TotalDownloadCount;
            TotalDownloadBytes = downloader.TotalDownloadBytes;
        }

        /// <summary>
        /// 设置进度回调
        /// </summary>
        public DownloadHandle OnProgress(DownloadProgressCallback callback)
        {
            _onProgress = callback;
            return this;
        }

        /// <summary>
        /// 设置错误回调
        /// </summary>
        public DownloadHandle OnError(DownloadErrorCallback callback)
        {
            _onError = callback;
            return this;
        }

        /// <summary>
        /// 设置完成回调
        /// </summary>
        public DownloadHandle OnComplete(Action<bool> callback)
        {
            _onComplete = callback;
            return this;
        }

        /// <summary>
        /// 开始下载
        /// </summary>
        public void Start()
        {
            if (_downloader == null)
            {
                IsDone = true;
                _onComplete?.Invoke(false);
                return;
            }

            // 开始下载
            _downloader.BeginDownload();

            // 在 Unity 中使用协程或 Update 来检查进度
            // YooAsset 2.3.x 不支持回调方式，需要轮询
            CheckProgress();
        }

        private void CheckProgress()
        {
            // 如果还有未完成的下载，更新进度
            if (!_downloader.IsDone)
            {
                CurrentDownloadCount = _downloader.CurrentDownloadCount;
                CurrentDownloadBytes = _downloader.CurrentDownloadBytes;
                Progress = TotalDownloadBytes > 0 ? (float)CurrentDownloadBytes / TotalDownloadBytes : 0f;

                _onProgress?.Invoke(TotalDownloadCount, CurrentDownloadCount, TotalDownloadBytes, CurrentDownloadBytes);

                // 如果下载失败
                if (_downloader.Status == EOperationStatus.Failed)
                {
                    _error = _downloader.Error;
                    IsDone = true;
                    _onError?.Invoke("", _error);
                    _onComplete?.Invoke(false);
                    return;
                }

                // 继续等待下一帧检查
                // 在实际使用中，调用者需要每帧调用 Update() 来检查进度
            }
            else
            {
                // 下载完成
                CurrentDownloadCount = _downloader.CurrentDownloadCount;
                CurrentDownloadBytes = _downloader.CurrentDownloadBytes;
                Progress = 1f;
                IsDone = true;

                if (_downloader.Status == EOperationStatus.Succeed)
                {
                    _onProgress?.Invoke(TotalDownloadCount, TotalDownloadCount, TotalDownloadBytes, TotalDownloadBytes);
                    _onComplete?.Invoke(true);
                }
                else
                {
                    _error = _downloader.Error;
                    _onError?.Invoke("", _error);
                    _onComplete?.Invoke(false);
                }
            }
        }

        /// <summary>
        /// 更新下载状态（每帧调用）
        /// </summary>
        public void Update()
        {
            if (IsDone || _downloader == null)
                return;

            CheckProgress();
        }

        /// <summary>
        /// 取消下载
        /// </summary>
        public void Cancel()
        {
            if (_downloader != null && !IsDone)
            {
                _downloader.CancelDownload();
                IsDone = true;
                _error = "Download cancelled";
            }
        }
    }
}
