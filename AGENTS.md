# Tales9

体素风格开放世界 RPG（借鉴 Cube World），单机优先、架构预留多人。基于 Unity 2022.3.62f3 LTS + URP。

## 仓库结构

- `Assets/` — 游戏内容：`Scripts/` 按系统分模块（Voxel/Player/Items/Crafting/World/Combat/Save/UI），`Scenes/` 场景，`Settings/` URP 管线资产，`Arts/` 美术资源
- `docs/` — 设计文档：`architecture.md` 架构，`roadmap.md` 路线图，`adr/` 决策记录
- 根目录文档：`CONTEXT.md` 术语词典、`AGENTS.md` 本文件

## 开发命令

项目无 npm/pytest 等工具链，一切检查通过 Unity 批处理完成。

### 编译检查（强制）

在项目根目录执行（`<UNITY>` 替换为 `D:\Program Files\Unity Hub\Unity\2022.3.62f3\Editor\Unity.exe`）：

```powershell
& "<UNITY>" -batchmode -nographics -quit -projectPath <项目绝对路径> -logFile -
```

检查日志中不得出现 `error CS` 或 `Scripts have compiler errors`。退出码 0 且无编译错误即通过。

### 单元测试

```powershell
& "<UNITY>" -batchmode -nographics -runTests -projectPath <项目绝对路径> -testPlatform EditMode -testResults results.xml -logFile -
```

### 根目录 /check 命令

执行 `/check` 统一跑「编译检查 + 全部 EditMode 测试」，并汇报结果。

## 强制检查

提交前必须通过：编译检查（零编译错误）+ 相关 EditMode 测试通过。

## 提交规范

- 使用 Conventional Commits，提交信息用**中文**（参考本仓库及 DeadByNature / FishONU 历史）。
- 例如：`feat(voxel): 实现 chunk 网格合并`、`fix(player): 修复跳跃判定穿透`、`chore: 初始化项目骨架`。
- 二进制资产（模型、贴图、音频）通过 Git LFS 提交。

## 术语

先读 [CONTEXT.md](./CONTEXT.md)，严格遵守其中词汇。禁止使用 Avoid 列表里的词。

## 文档写作规范

项目内文档遵循全局规范，优先级：准确性 > 生动性 > 鲜明性 > 简单性。

- 总-分结构，每段一个小主题，段首一句说清本段内容。
- 白话优先，避免生造概念；好比喻一句顶十句解释。
- 观点要鲜明，禁止"各有优劣"式打太极。
- 少用 markdown 修饰，文档是拿来速读的。

## 开发流程

1. 开发前先对齐设计：需求不清晰时先问清楚再动手。
2. 代码结构遵循 [docs/architecture.md](./docs/architecture.md) 的模块划分与分层约定。
3. 完成后跑 `/check`，通过后向用户汇报，由用户决定是否提交。