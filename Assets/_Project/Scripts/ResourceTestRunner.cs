using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TinySect.Resources;

namespace TinySect
{
    /// <summary>
    /// 资源管理系统测试脚本
    /// </summary>
    public class ResourceTestRunner : MonoBehaviour
    {
        [Header("UI 引用")]
        [SerializeField] private Text _logText;
        [SerializeField] private Image _testImage;
        [SerializeField] private Button _loadButton;
        [SerializeField] private Button _cleanupButton;

        [Header("测试资源路径")]
        [SerializeField] private string _testCubePath = "Assets/_Project/Common/Prefabs/TestCube.prefab";
        [SerializeField] private string _testSpritePath = "Assets/_Project/Common/Textures/TestSprite.png";
        [SerializeField] private string _testConfigPath = "Assets/_Project/Common/Configs/TestConfig.asset";

        private void Start()
        {
            Log("=== ResourceTestRunner Started ===");
            Log("Click 'Load' button to test resource loading");

            // 绑定按钮事件
            if (_loadButton != null)
                _loadButton.onClick.AddListener(OnLoadButtonClicked);
            if (_cleanupButton != null)
                _cleanupButton.onClick.AddListener(OnCleanupButtonClicked);
        }

        private void Update()
        {
            ResourceManager.Update();
        }

        private void OnLoadButtonClicked()
        {
            Log("\n--- Starting Load Test ---");
            StartCoroutine(LoadTestCoroutine());
        }

        private IEnumerator LoadTestCoroutine()
        {
            // 初始化 ResourceManager（异步，需等待完成）
            Log("Initializing ResourceManager...");
            ResourceManager.Initialize();

            while (!ResourceManager.IsInitialized)
                yield return null;
            Log("ResourceManager initialized successfully!");

            // 测试 1: 加载预制体
            Log($"Loading TestCube from: {_testCubePath}");
            var cubeHandle = ResourceManager.LoadAssetAsync<GameObject>(_testCubePath);

            if (cubeHandle == null)
            {
                Log("Failed to create load handle for TestCube");
                yield break;
            }

            // 等待加载完成
            while (!cubeHandle.IsDone)
            {
                Log($"Loading progress: {cubeHandle.Progress * 100:F1}%");
                yield return null;
            }

            if (!string.IsNullOrEmpty(cubeHandle.Error))
            {
                Log($"Error loading TestCube: {cubeHandle.Error}");
            }
            else
            {
                var cubePrefab = cubeHandle.GetAsset<GameObject>();
                if (cubePrefab != null)
                {
                    var instance = Instantiate(cubePrefab);
                    instance.name = "Loaded_TestCube";
                    Log($"TestCube loaded and instantiated: {instance.name}");
                }
                else
                {
                    Log("TestCube asset is null");
                }
            }

            // 测试 2: 加载图片
            Log($"\nLoading TestSprite from: {_testSpritePath}");
            var spriteHandle = ResourceManager.LoadAssetAsync<Sprite>(_testSpritePath);

            if (spriteHandle != null)
            {
                while (!spriteHandle.IsDone)
                {
                    yield return null;
                }

                if (!string.IsNullOrEmpty(spriteHandle.Error))
                {
                    Log($"Error loading TestSprite: {spriteHandle.Error}");
                }
                else
                {
                    var sprite = spriteHandle.GetAsset<Sprite>();
                    if (_testImage != null && sprite != null)
                    {
                        _testImage.sprite = sprite;
                        Log("TestSprite loaded and set to Image");
                    }
                    else
                    {
                        Log("TestSprite loaded but image is null or sprite is null");
                    }
                }
            }

            // 测试 3: 加载配置
            Log($"\nLoading TestConfig from: {_testConfigPath}");
            var configHandle = ResourceManager.LoadAssetAsync<TestConfig>(_testConfigPath);

            if (configHandle != null)
            {
                while (!configHandle.IsDone)
                {
                    yield return null;
                }

                if (!string.IsNullOrEmpty(configHandle.Error))
                {
                    Log($"Error loading TestConfig: {configHandle.Error}");
                }
                else
                {
                    var config = configHandle.GetAsset<TestConfig>();
                    if (config != null)
                    {
                        Log($"TestConfig loaded: name={config.testName}, value={config.testValue}");
                        Log($"Description: {config.testDescription}");
                    }
                    else
                    {
                        Log("TestConfig asset is null");
                    }
                }
            }

            Log("\n--- Load Test Completed ---");
        }

        private void OnCleanupButtonClicked()
        {
            Log("\n--- Cleanup ---");
            ResourceManager.Cleanup();
            Log("Cleanup completed");
        }

        private void Log(string message)
        {
            Debug.Log($"[ResourceTestRunner] {message}");
            if (_logText != null)
            {
                _logText.text += message + "\n";
            }
        }

        private void OnDestroy()
        {
            ResourceManager.Destroy();
        }
    }
}
