using System;
using System.Collections.Generic;

namespace TechCosmos.InputSystem.Runtime
{
    /// <summary>
    /// 输入路由器：接收 Intent 并分发给已注册的 Handler。
    /// 不感知 Skill、Target、Combat 等任何其它框架。
    /// </summary>
    public sealed class InputHub : IInputEmitter
    {
        private readonly List<IInputIntentHandler> _globalHandlers = new();
        private readonly Dictionary<string, List<IInputIntentHandler>> _actionHandlers = new();
        private readonly List<IInputGate> _gates = new();

        public event Action<InputIntent> OnIntentEmitted;

        public void RegisterGate(IInputGate gate)
        {
            if (gate != null && !_gates.Contains(gate))
                _gates.Add(gate);
        }

        public void UnregisterGate(IInputGate gate) => _gates.Remove(gate);

        public void RegisterHandler(IInputIntentHandler handler)
        {
            if (handler != null && !_globalHandlers.Contains(handler))
                _globalHandlers.Add(handler);
        }

        public void UnregisterHandler(IInputIntentHandler handler)
        {
            if (handler == null) return;
            _globalHandlers.Remove(handler);

            foreach (var pair in _actionHandlers)
                pair.Value.Remove(handler);
        }

        public void RegisterHandler(string actionId, IInputIntentHandler handler)
        {
            if (string.IsNullOrEmpty(actionId) || handler == null) return;

            if (!_actionHandlers.TryGetValue(actionId, out var list))
            {
                list = new List<IInputIntentHandler>();
                _actionHandlers[actionId] = list;
            }

            if (!list.Contains(handler))
                list.Add(handler);
        }

        public void UnregisterHandler(string actionId, IInputIntentHandler handler)
        {
            if (string.IsNullOrEmpty(actionId) || handler == null) return;
            if (_actionHandlers.TryGetValue(actionId, out var list))
                list.Remove(handler);
        }

        public void Emit(in InputIntent intent)
        {
            if (!intent.IsValid) return;

            for (int i = 0; i < _gates.Count; i++)
            {
                if (!_gates[i].Allows(intent))
                    return;
            }

            OnIntentEmitted?.Invoke(intent);

            if (DispatchConsumable(_globalHandlers, intent))
                return;

            if (_actionHandlers.TryGetValue(intent.actionId, out var actionList))
                DispatchConsumable(actionList, intent);
        }

        private static bool DispatchConsumable(List<IInputIntentHandler> handlers, in InputIntent intent)
        {
            for (int i = 0; i < handlers.Count; i++)
            {
                if (handlers[i] is IConsumableInputHandler consumable)
                {
                    if (consumable.TryHandleIntent(intent))
                        return true;
                    continue;
                }

                handlers[i].HandleIntent(intent);
            }

            return false;
        }
    }
}
