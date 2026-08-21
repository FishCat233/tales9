# Tales9 路线图

项目进度由 GitHub Issue 与 Project board 管理：<https://github.com/users/FishCat233/projects/8>

> 方向调整：2026-08-21 起，项目向 Cube World 式收敛（细体素、节点交互、技能战斗），见 [ADR 0003](./adr/0003-cube-world-style-voxel-world.md)。已完成 Issue 的对应代码按新方向改造。

## 交付顺序

按下列 Issue 顺序开发，每个 Issue 都是一个可运行的切片，前一个未完成不进入下一个：

1. [#1 体素引擎基础：chunk 生成、网格合并、碰撞](https://github.com/FishCat233/tales9/issues/1)
2. [#2 第三人称角色控制](https://github.com/FishCat233/tales9/issues/2)
3. [#3 草原生物群系地形生成](https://github.com/FishCat233/tales9/issues/3)
4. [#4 采集系统：工具与材料](https://github.com/FishCat233/tales9/issues/4)
5. [#5 背包系统](https://github.com/FishCat233/tales9/issues/5)
6. [#6 合成系统：工作台与配方](https://github.com/FishCat233/tales9/issues/6)
7. [#7 战斗系统：敌人与掉落](https://github.com/FishCat233/tales9/issues/7)
8. [#8 装备成长与第二生物群系](https://github.com/FishCat233/tales9/issues/8)
9. [#9 存档系统](https://github.com/FishCat233/tales9/issues/9)
10. [#10 打磨与演示场景](https://github.com/FishCat233/tales9/issues/10)

## 验收标准

每个 Issue 的 body 里写有验收标准，完成该 Issue 时逐条核对，全部满足才可标记为 Done。

## 明确不做

无限世界、多人联机、坐骑、宠物、任务/NPC、天气昼夜循环、复杂建造蓝图、村庄。