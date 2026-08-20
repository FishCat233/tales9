---
description: 审查未提交改动，对齐项目规范，给出 PASS/FAIL 裁决
agent: review
subtask: true
---

以预审员身份审查 Tales9 未提交的改动，对照项目规范给出**明确 PASS / FAIL 裁决**。审查目的是把住质量关，只做审查报告，不修改任何代码。

## 审查依据

以根目录 `CONTEXT.md`、`AGENTS.md`、`docs/architecture.md` 为唯一准绳：

- **术语**: 是否使用 CONTEXT.md 中的词汇，是否出现 Avoid 列表里的词
- **架构**: 是否遵循 architecture.md 的模块划分与分层约定（状态层与表现层分离）
- **范围**: 改动是否超出 roadmap.md 当前里程碑的范围
- **提交规范**: 提交信息是否符合 Conventional Commits + 中文

## 审查步骤

1. 读规范文档（CONTEXT.md / AGENTS.md / docs/architecture.md / docs/roadmap.md）
2. 执行 `git diff` 和 `git log` 查看改动范围
3. 逐条核对上述依据
4. 实际运行强制检查验证（编译检查 + EditMode 测试），不能只靠推理

## 汇报格式

```
## 审查结论：通过 PASS / 不通过 FAIL

### 必须修复（FAIL 项）
- 位置：文件:行号
- 问题：描述
- 修复方向

### 建议改进（通过但值得优化）
- 位置、问题、建议

### 通过项
- 列出符合的规范要求
```

只输出审查报告，不改任何文件。