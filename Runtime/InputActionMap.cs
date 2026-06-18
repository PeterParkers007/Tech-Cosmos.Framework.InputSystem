using System;
using System.Collections.Generic;

namespace TechCosmos.InputSystem.Runtime
{
    /// <summary>
    /// 动作绑定表：将原始键/轴映射为 actionId。纯数据，不含设备读取逻辑。
    /// </summary>
    [Serializable]
    public sealed class InputActionMap
    {
        public List<InputBindingEntry> bindings = new();

        public bool TryGetActionId(string bindingId, out string actionId)
        {
            for (int i = 0; i < bindings.Count; i++)
            {
                if (bindings[i].bindingId == bindingId)
                {
                    actionId = bindings[i].actionId;
                    return true;
                }
            }

            actionId = null;
            return false;
        }
    }

    [Serializable]
    public struct InputBindingEntry
    {
        public string bindingId;
        public string actionId;
        public int slot;
    }
}
