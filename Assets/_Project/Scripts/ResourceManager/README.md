# 资源管理系统 (YooAsset)

## 概述

本项目使用 [YooAsset 2.3.18](https://github.com/tuyoogame/YooAsset) 作为资源管理方案，实现 AssetBundle 打包、异步加载和热更新功能。

### 功能特性

- 基于 AssetBundle 的资源打包
- 异步加载，支持取消操作
- 热更新支持（版本检查 + 下载）
- 编辑器模拟模式（无需打包即可测试）
- 简洁的 API 封装
- 支持多种资源类型（Prefab、Sprite、Audio、Config 等）

## 安装配置

### 1. YooAsset 安装

YooAsset 通过 OpenUPM 安装：

```bash
openupm add com.tuyoogame.yooasset
```

或手动添加到 `Packages/manifest.json`：

```json
{
  "dependencies": {
    "com.tuyoogame.yooasset": "2.3.18"
  },
  "scopedRegistries": [
    {
      "name": "package.openupm.com",
      "url": "https://package.openupm.com",
      "scopes": ["com.tuyoogame.yooasset"]
    }
  ]
}
```

### 2. 创建配置文件

1. 右键 `Assets/_Project/ScriptableObjects/`
2. 选择 `Create > TinySect > ResourceConfig`
3. 配置服务器地址（热更新时使用）

## 快速开始

### 初始化

```csharp
using TinySect.Resources;

// 游戏启动时初始化
void Start()
{
    // 方式1：使用配置文件
    var config = Resources.Load<ResourceConfig>("ResourceConfig");
    ResourceManager.Initialize(config);

    // 方式2：使用默认配置
    ResourceManager.Initialize();
}
```

### 异步加载资源

```csharp
using TinySect.Resources;

// 异步加载
var handle = ResourceManager.LoadAssetAsync<GameObject>("Assets/_Project/Common/Prefabs/Player.prefab");

// 等待加载完成（在协程中）
yield return new WaitUntil(() => handle.IsDone);

if (string.IsNullOrEmpty(handle.Error))
{
    var player = handle.GetAsset<GameObject>();
    Instantiate(player);
}

// 使用后释放
handle.Release();
```

### 同步加载

```csharp
var handle = ResourceManager.LoadAssetSync<GameObject>("Assets/_Project/Common/Prefabs/Player.prefab");
if (string.IsNullOrEmpty(handle.Error))
{
    var player = handle.GetAsset<GameObject>();
    Instantiate(player);
}
```

### 实例化 GameObject

```csharp
// 同步实例化
var instance = handle.Instantiate(parent);

// 异步实例化
handle.InstantiateAsync(obj => {
    if (obj != null)
        Debug.Log("Instantiated: " + obj.name);
}, parent);
```

## 热更新流程

### 1. 检查更新

```csharp
var checkHandle = ResourceManager.CheckUpdate();
checkHandle.OnComplete(result => {
    if (result != null && result.NeedUpdate)
    {
        Debug.Log($"需要下载: {result.TotalDownloadCount} 个文件");
        Debug.Log($"下载大小: {result.TotalDownloadBytes / 1024f / 1024f:F2} MB");
    }
});
checkHandle.Start();
```

### 2. 下载更新

```csharp
var downloadHandle = ResourceManager.CreateDefaultDownloader();
downloadHandle.OnProgress((totalCount, currentCount, totalBytes, currentBytes) => {
    Debug.Log($"进度: {currentCount}/{totalCount}, {currentBytes * 100f / totalBytes:F1}%");
});
downloadHandle.OnComplete(success => {
    if (success)
        Debug.Log("下载完成");
});
downloadHandle.Start();
```

### 3. 取消下载

```csharp
downloadHandle.Cancel();
```

## 打包指南

### 配置 YooAsset 资源收集器

1. 打开菜单 `YooAsset > AssetBundle Collector`
2. 设置 Package Name: `DefaultPackage`
3. 添加收集器组:
   - Group: `common`
   - Collector: `Assets/_Project/Common/`
4. 保存配置

### 使用编辑器工具

1. 菜单 `Tools > YooAsset > Build AssetBundle`
2. 点击 "打开 YooAsset 打包窗口"
3. 选择目标平台和构建模式
4. 执行打包

### 命令行打包 (CI/CD)

```bash
Unity.exe -quit -batchmode -projectPath "path/to/project" \
  -executeMethod YooAsset.AssetBundleBuilder.Build \
  --platform=WebGL
```

## 资源组织

### 目录结构

```
Assets/_Project/
├── Common/              # 公共资源（常驻内存）
│   ├── Prefabs/
│   ├── Textures/
│   ├── Audio/
│   └── Configs/
└── Modules/             # 模块资源（按需加载卸载）
    ├── Login/
    ├── Battle/
    ├── Shop/
    └── Rogue/
```

## API 参考

### ResourceManager

| 方法 | 说明 |
|------|------|
| `Initialize(config)` | 初始化资源管理系统 |
| `InitializeWithHostMode(config, callback)` | 初始化为联机模式（支持热更新） |
| `Destroy()` | 销毁资源管理系统 |
| `LoadAssetAsync<T>(path)` | 异步加载资源 |
| `LoadAssetSync<T>(path)` | 同步加载资源 |
| `CheckUpdate()` | 检查资源更新 |
| `CreateDefaultDownloader()` | 创建默认下载器 |
| `CreateDownloader(result)` | 从检查结果创建下载器 |
| `ClearUnusedCache()` | 清理未使用的缓存 |
| `Cleanup()` | 清理资源 |
| `Update()` | 更新活动句柄（每帧调用） |

### ResourceHandle

| 属性/方法 | 说明 |
|-----------|------|
| `IsDone` | 是否加载完成 |
| `Progress` | 加载进度 (0-1) |
| `Error` | 错误信息 |
| `Asset` | 资源对象 |
| `GetAsset<T>()` | 获取指定类型的资源 |
| `Instantiate(parent)` | 同步实例化 GameObject |
| `InstantiateAsync(callback, parent)` | 异步实例化 GameObject |
| `Release()` | 释放资源句柄 |

### UpdateCheckHandle

| 属性/方法 | 说明 |
|-----------|------|
| `IsDone` | 是否检查完成 |
| `Progress` | 检查进度 (0-1) |
| `Error` | 错误信息 |
| `Result` | 检查结果 |
| `OnProgress(callback)` | 设置进度回调 |
| `OnComplete(callback)` | 设置完成回调 |
| `Start()` | 开始检查 |
| `Cancel()` | 取消检查 |

### UpdateCheckResult

| 属性 | 说明 |
|------|------|
| `NeedUpdate` | 是否需要更新 |
| `TotalDownloadCount` | 需要下载的文件数 |
| `TotalDownloadBytes` | 需要下载的字节数 |
| `CurrentVersion` | 当前资源版本 |
| `LatestVersion` | 最新资源版本 |
| `Downloader` | 下载器（用于后续下载） |

### DownloadHandle

| 属性/方法 | 说明 |
|-----------|------|
| `IsDone` | 是否下载完成 |
| `Progress` | 下载进度 (0-1) |
| `Error` | 错误信息 |
| `TotalDownloadCount` | 总文件数 |
| `CurrentDownloadCount` | 已下载文件数 |
| `TotalDownloadBytes` | 总字节数 |
| `CurrentDownloadBytes` | 已下载字节数 |
| `OnProgress(callback)` | 设置进度回调 |
| `OnError(callback)` | 设置错误回调 |
| `OnComplete(callback)` | 设置完成回调 |
| `Start()` | 开始下载 |
| `Cancel()` | 取消下载 |

### ResourceConfig

| 属性 | 说明 |
|------|------|
| `packageName` | 资源包名称（默认: DefaultPackage） |
| `defaultHostServer` | 默认资源服务器地址 |
| `fallbackHostServer` | 备用资源服务器地址 |
| `useLocalBuildInEditor` | 编辑器下使用本地资源 |
| `maxCacheSizeMB` | 最大缓存大小(MB) |
| `downloadRetryCount` | 下载失败重试次数 |
| `downloadingMaxNumber` | 并发下载数 |

## 测试

### 测试场景

打开 `Assets/_Project/Scenes/ResourceTest.unity` 运行测试：

1. 场景包含 UI 界面：日志显示、测试图片、加载/清理按钮
2. 点击 "Load" 按钮测试资源加载
3. 点击 "Cleanup" 按钮清理资源

### 测试资源

- `Assets/_Project/Common/Prefabs/TestCube.prefab` - 测试预制体
- `Assets/_Project/Common/Textures/TestSprite.png` - 测试精灵图
- `Assets/_Project/Common/Configs/TestConfig.asset` - 测试配置

## 常见问题

### Q: 编辑器下加载失败？

确保 `ResourceConfig` 中 `useLocalBuildInEditor` 为 true（默认值）。

### Q: 编译错误 "CS0234: The type or namespace name 'ResourceManager' does not exist"?

这是命名空间冲突问题。本项目使用 `TinySect.Resources` 命名空间：

```csharp
using TinySect.Resources;  // 正确
// using TinySect.ResourceManager;  // 错误，不要使用
```

### Q: 如何添加新资源？

1. 将资源放入 `Assets/_Project/Common/` 或 `Assets/_Project/Modules/`
2. 在 YooAsset 资源收集器中配置
3. 重新打包

### Q: 热更新服务器如何配置？

1. 部署打包输出目录到 CDN 服务器
2. 在 `ResourceConfig` 中设置 `defaultHostServer` 和 `fallbackHostServer`
3. 使用 `InitializeWithHostMode()` 初始化
4. 运行时调用 `CheckUpdate()` 和下载更新

### Q: 如何在编辑器中强制使用 AssetBundle 模式？

```csharp
ResourceManager.ForceLocalMode = false;
ResourceManager.Initialize(config);
```

### Q: Burst 编译器警告？

Burst 编译器的 "Failed to find entry-points" 警告不影响资源管理系统功能，可以忽略。
