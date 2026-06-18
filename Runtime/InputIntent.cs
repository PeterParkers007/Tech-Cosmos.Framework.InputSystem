using System;
using TechCosmos.Core.Runtime;

namespace TechCosmos.InputSystem.Runtime
{
    /// <summary>
    /// 输入意图：本框架对外唯一输出契约。
    /// 不包含技能、目标、战斗语义；由项目 Adapter 映射到其它系统。
    /// </summary>
    [Serializable]
    public struct InputIntent
    {
        /// <summary>动作标识，如 "SkillQ"、"Confirm"、"Cancel"。</summary>
        public string actionId;

        /// <summary>意图阶段。</summary>
        public InputPhase phase;

        /// <summary>可选槽位索引，项目自定义含义（0=Q 等）。</summary>
        public int slot;

        /// <summary>产生意图的控制器/玩家实体。</summary>
        public EntityHandle controller;

        /// <summary>逻辑时间戳（秒）。</summary>
        public float timestamp;

        /// <summary>扩展参数，供 Adapter 读取，Input 系统本身不解析。</summary>
        public Blackboard payload;

        public InputIntent(
            string actionId,
            InputPhase phase,
            EntityHandle controller = default,
            int slot = -1,
            float timestamp = 0f,
            Blackboard payload = null)
        {
            this.actionId = actionId;
            this.phase = phase;
            this.controller = controller;
            this.slot = slot;
            this.timestamp = timestamp;
            this.payload = payload;
        }

        public bool IsValid => !string.IsNullOrEmpty(actionId) && phase != InputPhase.None;
    }
}
