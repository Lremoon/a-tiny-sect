# YooAsset 资源管理系统集成设计

> 创建日期: 2026-04-07
> 状态: 实现计划已完成，待执行

## 1. 概述

### 1.1 目标

为项目集成 YooAsset 资源管理系统，实现：
- AssetBundle 打包和加载
- 热更新支持（从远程服务器下载更新资源）
- 简洁易用的 API 封装
- 编辑器打包工具
- 完整的测试验证

### 1.2 技术选型

| 技术 | 选择 | 理由 |
|------|------|------|
| 资源管理方案 | YooAsset | 开源、轻量、支持热更新、Unity 6 兼容 |
| 封装策略 | 最小化封装 | 降低学习成本，贴近 YooAsset 原生用法 |
| 资源组织 | 混合方式 | Common 公共资源 + Modules 模块资源 |

### 1.3 YooAsset 简介

YooAsset 是一套开源的 Unity 资源管理系统，主要特性：
- 基于 AssetBundle 的资源打包
- 支持热更新和版本管理
- 支持异步加载和依赖管理
- 提供编辑器工具

GitHub: https://github.com/tuyoogame/YooAsset

## 2. 项目结构

```
Assets/_Project/
├── Scripts/
│   └── ResourceManager/                 # 资源管理模块
│       ├── ResourceManager.cs           # 核心封装类
│       ├── ResourceHandle.cs            # 资源加载句柄
│       ├── DownloadHandle.cs            # 下载句柄
│       ├── UpdateCheckHandle.cs         # 更新检查句柄
│       ├── ResourceConfig.cs            # ScriptableObject 配置
│       └── Editor/
│           └── BuildAssetWindow.cs      # 打包工具窗口
├── Prefabs/
│   └── Test/                            # 测试用预制体
├── Scenes/
│   └── ResourceTest.unity               # 测试场景
└── ScriptableObjects/
    └── ResourceConfig.asset             # 资源配置实例

Assets/_Project/
├── Common/                              # 公共资源（常驻内存）
│   ├── Prefabs/
│   ├── Textures/
│   ├── Audio/
│   └── Configs/
│
└── Modules/                             # 模块资源（按需加载卸载）
    ├── Login/
    ├── Battle/
    ├── Shop/
    └── Rogue/

Bundles/                                 # 打包输出目录
├── Android/
├── WebGL/
├── iOS/
└── Standalone/
```

## 3. 核心类设计

### 3.1 ResourceManager.cs

主要职责：初始化 YooAsset、提供加载/下载 API、管理资源包

```csharp
namespace TinySect.ResourceManager
{
    public static class ResourceManager
    {
        // ========== 初始化 ==========

        /// <summary>
        /// 初始化资源管理系统
        /// </summary>
        /// <param name="defaultPackage">默认资源包名称，默认为 "DefaultPackage"</param>
        public static void Initialize(string defaultPackage = "DefaultPackage");

        /// <summary>
        /// 销毁资源管理系统
        /// </summary>
        public static void Destroy();

        // ========== 更新检查 ==========

        /// <summary>
        /// 检查资源更新
        /// </summary>
        /// <returns>更新检查句柄</returns>
        public static UpdateCheckHandle CheckUpdate();

        // ========== 下载 ==========

        /// <summary>
        /// 下载资源更新
        /// </summary>
        /// <returns>下载句柄</returns>
        public static DownloadHandle DownloadUpdate();

        // ========== 加载 ==========

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="assetPath">资源路径，如 "Assets/_Project/Common/Prefabs/Player.prefab"</param>
        /// <returns>资源句柄</returns>
        public static ResourceHandle LoadAssetAsync<T>(string assetPath) where T : Object;

        /// <summary>
        /// 同步加载资源（仅限已下载到本地的资源）
        /// </summary>
        /// <typeparam name="T">资源类型</typeparam>
        /// <param name="assetPath">资源路径</param>
        /// <returns>资源对象</returns>
        public static T LoadAssetSync<T>(string assetPath) where T : Object;

        // ========== 清理 ==========

        /// <summary>
        /// 清理未使用的资源
        /// </summary>
        public static void Cleanup();
    }
}
```

### 3.2 ResourceHandle.cs

封装 YooAsset 的资源加载句柄，支持取消加载

```csharp
namespace TinySect.ResourceManager
{
    public class ResourceHandle : IDisposable
    {
        /// <summary>是否加载完成</summary>
        public bool IsDone { get; }

        /// <summary>加载进度 (0-1)</summary>
        public float Progress { get; }

        /// <summary>错误信息，null 表示成功</summary>
        public string Error { get; }

        /// <summary>加载完成的资源对象</summary>
        public Object AssetObject { get; }

        /// <summary>获取指定类型的资源</summary>
        public T GetAsset<T>() where T : Object;

        /// <summary>取消加载</summary>
        public void Cancel();

        /// <summary>释放资源（减少引用计数）</summary>
        public void Release();

        /// <summary>等待完成（协程用）</summary>
        public CustomYieldInstruction WaitForCompletion();

        /// <summary>实现 IDisposable</summary>
        public void Dispose();
    }
}
```

### 3.3 DownloadHandle.cs

封装下载句柄，支持取消下载和进度跟踪

```csharp
namespace TinySect.ResourceManager
{
    public class DownloadHandle : IDisposable
    {
        /// <summary>是否下载完成</summary>
        public bool IsDone { get; }

        /// <summary>下载进度 (0-1)</summary>
        public float Progress { get; }

        /// <summary>已下载字节数</summary>
        public long DownloadedBytes { get; }

        /// <summary>总字节数</summary>
        public long TotalBytes { get; }

        /// <summary>错误信息</summary>
        public string Error { get; }

        /// <summary>取消下载</summary>
        public void Cancel();

        /// <summary>等待完成（协程用）</summary>
        public CustomYieldInstruction WaitForCompletion();

        /// <summary>实现 IDisposable</summary>
        public void Dispose();
    }
}
```

### 3.4 UpdateCheckHandle.cs

封装更新检查句柄

```csharp
namespace TinySect.ResourceManager
{
    public class UpdateCheckHandle : IDisposable
    {
        /// <summary>是否检查完成</summary>
        public bool IsDone { get; }

        /// <summary>是否需要更新</summary>
        public bool NeedUpdate { get; }

        /// <summary>需要下载的总大小（字节）</summary>
        public long TotalDownloadSize { get; }

        /// <summary>错误信息</summary>
        public string Error { get; }

        /// <summary>取消检查</summary>
        public void Cancel();

        /// <summary>实现 IDisposable</summary>
        public void Dispose();
    }
}
```

### 3.5 ResourceConfig.cs

ScriptableObject 配置文件

```csharp
namespace TinySect.ResourceManager
{
    [CreateAssetMenu(fileName = "ResourceConfig", menuName = "TinySect/ResourceConfig")]
    public class ResourceConfig : ScriptableObject
    {
        /// <summary>热更新服务器地址，如 "http://your-server.com/assets"</summary>
        public string RemoteServerUrl;

        /// <summary>默认资源包名称</summary>
        public string DefaultPackageName = "DefaultPackage";

#if UNITY_EDITOR
        /// <summary>编辑器下是否使用本地资源（跳过 AssetBundle）</summary>
        public bool UseLocalBuildInEditor = true;
#endif
    }
}
```

## 4. 编辑器工具设计

### 4.1 BuildAssetWindow.cs

打包工具窗口，菜单入口：`Tools > YooAsset > Build AssetBundle`

```
┌─────────────────────────────────────────┐
│ YooAsset 打包工具                        │
├─────────────────────────────────────────┤
│ 资源包: [DefaultPackage    ▼]           │
│                                         │
│ 平台选择:                               │
│ [ ] Android                             │
│ [√] WebGL (抖音)                        │
│ [ ] iOS                                 │
│ [ ] Standalone (Steam)                  │
│                                         │
│ 构建模式:                               │
│ (•) 增量构建（推荐日常使用）            │
│ ( ) 强制重建（清空后重新打包）          │
│                                         │
│ 输出根目录: Bundles/                    │
│                                         │
│ ─── 资源组 ───                          │
│ [√] common        (12 assets)           │
│ [√] module_login  (5 assets)            │
│ [√] module_battle (28 assets)           │
│ [√] module_shop   (8 assets)            │
│ [√] module_rogue  (45 assets)           │
│                                         │
│ [打包选中平台]  [打包全部平台]           │
│                                         │
│ 命令行提示:                              │
│ Unity.exe -quit -batchmode              │
│   -executeMethod BuildBundles.Build     │
│   --platform=WebGL                      │
└─────────────────────────────────────────┘
```

### 4.2 命令行支持

支持 Jenkins CI/CD 调用：

```bash
# 打包单个平台
Unity.exe -quit -batchmode -projectPath "path/to/project" \
  -executeMethod TinySect.ResourceManager.Editor.BuildBundles.Build \
  -platform=WebGL

# 打包所有平台
Unity.exe -quit -batchmode -projectPath "path/to/project" \
  -executeMethod TinySect.ResourceManager.Editor.BuildBundles.BuildAll
```

## 5. 资源组织策略

### 5.1 分组规则

| 路径 | Group 名称 | 加载策略 |
|------|-----------|---------|
| `Assets/_Project/Common/` | `common` | 游戏启动时预加载，常驻内存 |
| `Assets/_Project/Modules/Login/` | `module_login` | 进入登录模块时加载，退出时卸载 |
| `Assets/_Project/Modules/Battle/` | `module_battle` | 进入战斗时加载，退出时卸载 |
| `Assets/_Project/Modules/Shop/` | `module_shop` | 进入商店时加载，退出时卸载 |
| `Assets/_Project/Modules/Rogue/` | `module_rogue` | 进入幻境时加载，退出时卸载 |

### 5.2 标记资源

> **注意**：YooAsset 的 "Addressable" 是它自己的资源寻址系统，与 Unity 官方的 Addressables 包是两套独立的系统。YooAsset 通过资源收集器（Asset Collector）配置哪些资源需要打包。

资源需要通过 YooAsset 的配置才能被打包：

1. 打开菜单 `YooAsset > AssetBundle Collector`
2. 添加资源收集组（Group），配置路径规则
3. 资源会自动按配置的路径被打包到对应的 Group

未来可以开发自动配置工具，根据项目目录结构自动生成收集器配置。

## 6. 测试方案

### 6.1 测试资源

创建 3 个测试资源用于验证功能：

| 资源 | 路径 | 用途 |
|------|------|------|
| TestCube.prefab | `Assets/_Project/Common/Prefabs/TestCube.prefab` | 预制体加载测试 |
| TestSprite.png | `Assets/_Project/Common/Textures/TestSprite.png` | 图片加载测试 |
| TestConfig.asset | `Assets/_Project/Common/Configs/TestConfig.asset` | ScriptableObject 加载测试 |

### 6.2 测试场景

测试场景 `ResourceTest.unity` 包含：

1. **初始化测试**：验证 ResourceManager 初始化成功
2. **加载测试**：
   - 异步加载 TestCube 并实例化到场景
   - 加载 TestSprite 显示到 UI Image
   - 加载 TestConfig 读取数据
3. **取消测试**：测试加载中途调用 Cancel()
4. **释放测试**：释放资源后验证内存清理

测试脚本 `ResourceTestRunner.cs` 自动执行上述流程并输出日志。

## 7. 热更新流程

### 7.1 流程图

```
游戏启动
    │
    ▼
初始化 ResourceManager
    │
    ▼
检查更新 (CheckUpdate)
    │
    ├── 不需要更新 ──→ 进入游戏
    │
    └── 需要更新
          │
          ▼
    显示更新提示（大小）
          │
          ▼
    下载更新 (DownloadUpdate)
          │
          ├── 失败 ──→ 显示错误，重试
          │
          └── 成功 ──→ 进入游戏
```

### 7.2 服务器目录结构

```
http://your-server.com/assets/
├── WebGL/
│   ├── package.version.txt        # 版本文件
│   ├── package.hash.txt           # 哈希文件
│   └── bundle_files...            # AssetBundle 文件
├── Android/
│   └── ...
└── iOS/
    └── ...
```

## 8. README 结构

```markdown
# 资源管理系统 (YooAsset)

## 概述
- 什么是 YooAsset
- 为什么选择 YooAsset
- 功能特性

## 安装配置
- 通过 Package Manager 安装 YooAsset
- 创建 ResourceConfig 配置文件
- 配置服务器地址

## 快速开始
### 初始化
### 加载资源
### 释放资源

## 资源组织
- Common 公共资源
- Modules 模块资源
- 如何标记 Addressable

## 热更新
- 检查更新
- 下载更新
- 服务器配置

## 打包指南
- 使用打包工具窗口
- 命令行打包（CI/CD）
- 输出目录说明

## API 参考
- ResourceManager
- ResourceHandle
- DownloadHandle
- UpdateCheckHandle

## 常见问题
```

## 9. 实现步骤

1. **安装 YooAsset**：通过 Package Manager 添加 Git URL
2. **创建目录结构**：创建 ResourceManager、Common、Modules 目录
3. **实现核心类**：ResourceManager、各种 Handle 类
4. **实现编辑器工具**：BuildAssetWindow
5. **创建测试资源**：TestCube、TestSprite、TestConfig
6. **创建测试场景**：ResourceTest.unity + ResourceTestRunner.cs
7. **编写 README**：完整的使用文档
8. **验证测试**：打包 AssetBundle，加载测试

## 10. 风险与注意事项

1. **Unity 6 兼容性**：YooAsset 需要验证与 Unity 6000.3.12f1 的兼容性
2. **抖音小游戏限制**：WebGL 构建需要符合抖音小游戏的包体和加载限制
3. **服务器部署**：热更新需要配置 CDN 服务器
4. **资源引用计数**：需要注意释放资源，避免内存泄漏
