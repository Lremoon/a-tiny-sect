# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**小小宗门** (A Tiny Sect) — Unity3D 修仙宗门挂机游戏，目标平台为抖音小游戏。

> **注意**: 为使用 Unity MCP 功能，项目已重建。

- **引擎版本**: Unity 6000.3.12f1 (Unity 6)
- **渲染管线**: Universal Render Pipeline (URP) 3D
- **核心玩法**: 宗门挂机修炼 + 下山副本历练 + 幻境问心Rogue

## Project Structure

代码和资源统一放在 `Assets/_Project/` 目录下（尚未创建，需要时建立）：

```
Assets/_Project/
├── Scripts/           # 游戏逻辑代码
├── ScriptableObjects/ # 配置数据
├── Prefabs/           # 预制体
├── Scenes/            # 游戏场景
└── Resources/         # 动态加载资源
```

## Architecture

- **服务定位器 (ServiceLocator)**: 用于管理全局服务依赖
- **事件总线 (EventBus)**: 用于模块间解耦通信
- **ScriptableObject**: 用于游戏配置数据
- **JSON**: 用于本地存档
- **数值类型**: 资源数值使用 `double` 类型

## Development

### 打开项目

通过 Unity Hub 打开项目根目录（包含 `Assets/` 和 `ProjectSettings/` 的文件夹）。

### 主要场景

- `Assets/Scenes/SampleScene.unity`: 当前默认场景

### 关键依赖包

- `com.unity.render-pipelines.universal`: URP 渲染管线
- `com.unity.inputsystem`: 新输入系统
- `com.unity.ai.assistant`: Unity AI Assistant
- `glTFast`: glTF 模型导入/导出

### 构建目标

项目配置为抖音小游戏平台，构建时使用 Unity 的 WebGL 平台。

## Game Design

### 三大核心玩法

1. **打坐修炼（主界面挂机）**: 主界面挂机增长修为，产出各类资源，宗门内有资源、建筑、简略布景
2. **下山历练（战斗玩法）**: 参考《土豆兄弟》(Brotato)，减少rogue成分，改为局外培养
3. **幻境问心（Rogue玩法）**: 参考《寻道大千》弟子试炼 / 《卡皮巴拉go》(Capybara Go)，保留丰富的rogue成分

### 宗门角色

师傅、大师兄、小师妹、玩家

## Phase 计划

1. **Phase 1**: 核心循环
2. **Phase 2**: 角色修炼系统
3. **Phase 3**: 建筑升级系统
4. **Phase 4**: 离线奖励系统
5. **Phase 5**: 副本系统

## 设计文档

实现功能前请先阅读相关设计文档：

- [YooAsset 资源管理系统集成](docs/superpowers/specs/2026-04-07-yooasset-integration-design.md) — AssetBundle 打包、加载、热更新
