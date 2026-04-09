using UnityEngine;

namespace TinySect
{
    /// <summary>
    /// 测试配置 ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "TestConfig", menuName = "TinySect/TestConfig")]
    public class TestConfig : ScriptableObject
    {
        [Header("测试数据")]
        public string testName = "Test Config";
        public int testValue = 100;
        public string testDescription = "This is a test configuration file for ResourceManager testing.";
    }
}
