---
description: 运行 EditMode 单元测试
agent: build
---

运行 Tales9 的 EditMode 单元测试。

## 执行

在项目根目录执行：

```powershell
& "D:\Program Files\Unity Hub\Unity\2022.3.62f3\Editor\Unity.exe" -batchmode -nographics -runTests -projectPath <项目绝对路径> -testPlatform EditMode -testResults <临时目录>\results.xml -logFile -
```

## 汇报格式

- 列出通过/失败的用例数
- 失败时列出失败用例与原因，并给出修复建议