using UnityEngine;

namespace TinySect.Resources
{
    /// <summary>
    /// 资源管理系统配置
    /// </summary>
    [CreateAssetMenu(fileName = "ResourceConfig", menuName = "TinySect/ResourceConfig")]
    public class ResourceConfig : ScriptableObject
    {
        [Header("YooAsset 配置")]
        [Tooltip("资源包名称")]
        public string packageName = "DefaultPackage";

        [Tooltip("默认资源服务器地址")]
        public string defaultHostServer = "http://127.0.0.1:8080";

        [Tooltip("备用资源服务器地址")]
        public string fallbackHostServer = "http://127.0.0.1:8080";

        [Header("Editor 模式设置")]
        [Tooltip("在编辑器下使用本地资源而非 AssetBundle")]
        public bool useLocalBuildInEditor = true;

        [Header("缓存设置")]
        [Tooltip("最大缓存大小(MB)，超过会清理旧资源")]
        public int maxCacheSizeMB = 1024;

        [Tooltip("下载失败重试次数")]
        public int downloadRetryCount = 3;

        [Tooltip("并发下载数")]
        public int downloadingMaxNumber = 10;

        /// <summary>
        /// 获取默认配置（用于运行时）
        /// </summary>
        public static ResourceConfig GetDefaultConfig()
        {
            var config = CreateInstance<ResourceConfig>();
            return config;
        }
    }
}
