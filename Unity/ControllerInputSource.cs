using System;
using System.Collections.Generic;
using TechCosmos.Core.Runtime;
using TechCosmos.InputSystem.Runtime;
using UnityEngine;

namespace TechCosmos.InputSystem.Unity
{
    /// <summary>
    /// 项目层输入源：读取 Unity 输入并附带 Controller EntityHandle。
    /// 支持 Started(GetKeyDown) / Performed(可配置) / Canceled(GetKeyUp)。
    /// </summary>
    public sealed class ControllerInputSource : IInputSource
    {
        private readonly InputHub _hub;
        private readonly EntityHandle _controller;
        private readonly List<Binding> _bindings = new();

        public ControllerInputSource(InputHub hub, EntityHandle controller)
        {
            _hub = hub ?? throw new ArgumentNullException(nameof(hub));
            _controller = controller;
        }

        public void BindKey(KeyCode key, string actionId, int slot = -1, InputPhase phase = InputPhase.Performed)
        {
            _bindings.Add(new Binding(key, actionId, slot, phase, BindingTrigger.OnDown));
        }

        public void BindKeyUp(KeyCode key, string actionId, int slot = -1)
        {
            _bindings.Add(new Binding(key, actionId, slot, InputPhase.Canceled, BindingTrigger.OnUp));
        }

        public void BindKeyDown(KeyCode key, string actionId, int slot = -1)
        {
            _bindings.Add(new Binding(key, actionId, slot, InputPhase.Started, BindingTrigger.OnDown));
        }

        public void ClearBindings() => _bindings.Clear();

        public void Tick(float deltaTime)
        {
            float time = Time.time;

            for (int i = 0; i < _bindings.Count; i++)
            {
                var binding = _bindings[i];
                if (!binding.IsTriggered()) continue;

                _hub.Emit(new InputIntent(
                    binding.ActionId,
                    binding.Phase,
                    _controller,
                    binding.Slot,
                    time));
            }
        }

        private enum BindingTrigger { OnDown, OnUp }

        private readonly struct Binding
        {
            public KeyCode Key { get; }
            public string ActionId { get; }
            public int Slot { get; }
            public InputPhase Phase { get; }
            public BindingTrigger Trigger { get; }

            public Binding(KeyCode key, string actionId, int slot, InputPhase phase, BindingTrigger trigger)
            {
                Key = key;
                ActionId = actionId;
                Slot = slot;
                Phase = phase;
                Trigger = trigger;
            }

            public bool IsTriggered()
            {
                return Trigger == BindingTrigger.OnUp
                    ? Input.GetKeyUp(Key)
                    : Input.GetKeyDown(Key);
            }
        }
    }
}
