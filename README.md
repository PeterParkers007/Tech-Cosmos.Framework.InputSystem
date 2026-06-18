# Tech-Cosmos Input System

> **版本**: 1.0.0 | **命名空间**: `TechCosmos.InputSystem.Runtime` / `.Unity` | **Unity**: 2022.3+

---

## 1. 概述

独立的 **输入意图框架**。只回答一个问题：

> **「用户/AI 此刻做了什么输入动作？」**

不回答：打谁、放什么技能、造成多少伤害。

### 输出契约

唯一对外输出：`InputIntent`

```csharp
public struct InputIntent
{
    public string actionId;      // 如 "SkillQ", "Confirm", "Cancel"
    public InputPhase phase;     // Started / Performed / Canceled
    public int slot;             // 项目自定义槽位
    public EntityHandle controller;
    public float timestamp;
    public Blackboard payload;   // 扩展参数
}
```

---

## 2. 设计原则

| 原则 | 说明 |
|------|------|
| 零耦合 | 不引用 Skill / Target / Combat |
| 意图驱动 | 输出语义化 actionId，不是 KeyCode |
| 可替换源 | `IInputSource` 可接键盘、手柄、AI、网络回放 |
| 项目接线 | `IInputIntentHandler` 在项目 Adapter 实现 |

---

## 3. 架构

```
[设备层 UnityLegacyInputSource / 新 Input System / AI]
                    │
                    ▼ Emit(InputIntent)
              ┌───────────┐
              │ InputHub  │
              └─────┬─────┘
                    │ HandleIntent
                    ▼
         [项目 Adapter → Targeting / Skill / UI]
```

---

## 4. 快速开始

### 4.1 创建 Hub

```csharp
using TechCosmos.InputSystem.Runtime;

var inputHub = new InputHub();
inputHub.RegisterHandler(myAdapter);
```

### 4.2 Unity 键盘源

```csharp
using TechCosmos.InputSystem.Unity;

var source = new UnityLegacyInputSource(inputHub);
source.BindKey(KeyCode.Q, actionId: "SkillQ", slot: 0);
source.BindKey(KeyCode.Escape, actionId: "Cancel", phase: InputPhase.Performed);

var driver = gameObject.AddComponent<InputSystemDriver>();
driver.RegisterSource(source);
```

### 4.3 实现 Handler（项目层）

```csharp
public class MyInputAdapter : IInputIntentHandler
{
    public void HandleIntent(in InputIntent intent)
    {
        if (intent.actionId == "Cancel")
            // 通知 Targeting 取消...
            return;

        if (intent.phase == InputPhase.Performed)
            // 构造 TargetRequest 或 SkillContext...
    }
}
```

---

## 5. API 参考

| 类型 | 职责 |
|------|------|
| `InputHub` | 注册 Handler，分发 Intent |
| `IInputEmitter` | `Emit(in InputIntent)` |
| `IInputSource` | 每帧 `Tick`，从设备产生 Intent |
| `IInputIntentHandler` | 消费 Intent |
| `InputActionMap` | 绑定表数据（bindingId → actionId） |
| `UnityLegacyInputSource` | Unity 旧 Input 适配 |
| `InputSystemDriver` | MonoBehaviour 驱动 Tick |

---

## 6. 与 SkillSystem 集成（项目 Adapter）

Input **不调用** `TriggerEvent`。Adapter 负责：

```
InputIntent → TargetRequest / 直接 SkillContext → unit.TriggerEvent(...)
```

示例映射：

| actionId | 项目行为 |
|----------|----------|
| SkillQ | TargetRequest(mode=Unit) 或 TriggerEvent("OnSkillQ") |
| Confirm | 确认选目标 |
| Cancel | TargetingHub.Cancel |

---

## 7. 程序集

| 程序集 | 说明 |
|--------|------|
| `TechCosmos.InputSystem.Runtime` | 核心，无 Unity 引用 |
| `TechCosmos.InputSystem.Unity` | Unity 输入适配 |

依赖：`TechCosmos.Core.Runtime`

---

## 8. 扩展

### 新 Input System 包

实现 `IInputSource`，在 `Tick` 中 `hub.Emit(...)`。

### 网络输入

服务端校验后 `Emit` 相同结构的 `InputIntent`，本地与远端路径统一。

---

## 9. 禁止事项

- ❌ 在 Input 包内 `using TechCosmos.SkillSystem`
- ❌ 在 Input 包内 Raycast 选目标
- ❌ 在 Input 包内扣血

---

## 10. 常见问题

### Q: actionId 和 Skill 的 TriggerEvent 必须同名吗？

不必须。Adapter 负责映射，推荐保持语义一致便于维护。

### Q: 支持组合键吗？

在 `IInputSource` 实现中检测，Emit 一个合成 actionId 即可。

---

**Tech-Cosmos Input System** — 只管输入意图，不管游戏后果。
