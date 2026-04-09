#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace TinySect.Resources.Editor
{
    /// <summary>
    /// YooAsset 打包工具窗口
    /// </summary>
    public class BuildAssetWindow : EditorWindow
    {
        private BuildTarget _selectedPlatform = BuildTarget.WebGL;
        private bool _forceRebuild = false;
        private string _outputRoot = "Bundles";

        [MenuItem("Tools/YooAsset/Build AssetBundle")]
        public static void ShowWindow()
        {
            var window = GetWindow<BuildAssetWindow>("YooAsset 打包工具");
            window.minSize = new Vector2(400, 400);
            window.Show();
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("YooAsset 打包工具", EditorStyles.boldLabel);
            EditorGUILayout.Space(10);

            // 平台选择
            EditorGUILayout.LabelField("平台选择:", EditorStyles.label);
            _selectedPlatform = (BuildTarget)EditorGUILayout.EnumPopup("目标平台", _selectedPlatform);
            EditorGUILayout.Space(10);

            // 构建模式
            EditorGUILayout.LabelField("构建模式:", EditorStyles.label);
            _forceRebuild = EditorGUILayout.Toggle("强制重建", _forceRebuild);
            EditorGUILayout.Space(10);

            // 输出目录
            EditorGUILayout.LabelField("输出设置:", EditorStyles.label);
            _outputRoot = EditorGUILayout.TextField("输出根目录", _outputRoot);
            EditorGUILayout.Space(20);

            // 打包按钮
            if (GUILayout.Button("打开 YooAsset 打包窗口", GUILayout.Height(40)))
            {
                OpenYooAssetBuildWindow();
            }

            EditorGUILayout.Space(20);

            // 帮助信息
            EditorGUILayout.HelpBox(
                "请使用 YooAsset 官方打包工具进行资源打包:\n" +
                "菜单: YooAsset > AssetBundle Builder\n\n" +
                "打包前请先配置资源收集器:\n" +
                "菜单: YooAsset > AssetBundle Collector",
                MessageType.Info);
        }

        private void OpenYooAssetBuildWindow()
        {
            // 打开 YooAsset 官方打包窗口
            EditorApplication.ExecuteMenuItem("YooAsset/AssetBundle Builder");
        }
    }

    /// <summary>
    /// 命令行打包支持（简化版）
    /// </summary>
    public static class BuildBundles
    {
        public static void Build()
        {
            Debug.Log("[BuildBundles] 请使用 YooAsset 官方打包工具或 API 进行打包");
            Debug.Log("[BuildBundles] 参考: YooAsset.AssetBundleBuilder 类");
        }

        public static void BuildAll()
        {
            Debug.Log("[BuildBundles] 请使用 YooAsset 官方打包工具或 API 进行打包");
        }
    }
}
#endif
