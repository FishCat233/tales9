---
description: 运行全部强制检查（编译 + EditMode 测试）
agent: build
---

运行 Tales9 的全部强制检查，包括编译检查和 EditMode 单元测试。

## 编译检查

在项目根目录执行：

```powershell
& "D:\Program Files\Unity Hub\Unity\2022.3.62f3\Editor\Unity.exe" -batchmode -nographics -quit -projectPath <项目绝对路径> -logFile -
```

编译检查通过标准：退出码 0，且日志中无 `error CS`、无 `Scripts have compiler errors`。

## 单元测试

```powershell
& "D:\Program Files\Unity Hub\Unity\2022.3.62f3\Editor\Unity.exe" -batchmode -nographics -runTests -projectPath <项目绝对路径> -testPlatform EditMode -testResults <临时目录>\results.xml -logFile -
```

## 汇报格式

- 编译检查：通过 / 失败（失败列出日志中的错误行）
- 测试：列出通过/失败的用例数
- 任一失败：说明原因并给出修复建议，不通过不提交