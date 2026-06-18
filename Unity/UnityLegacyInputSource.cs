using System;
using System.Collections.Generic;
using TechCosmos.Core.Runtime;
using TechCosmos.InputSystem.Runtime;

namespace TechCosmos.InputSystem.Unity
{
    /// <summary>
    /// Unity 旧输入系统适配：读取 KeyCode，输出 InputIntent。
    /// 仅依赖 InputSystem + Core，不依赖 Skill/Target/Combat。
    /// </summary>
    public sealed class UnityLegacyInputSource : IInputSource
    {
        private readonly InputHub _hub;
        private readonly IInputClock _clock;
        private readonly List<LegacyKeyBinding> _bindings = new();

        public UnityLegacyInputSource(InputHub hub, IInputClock clock = null)
        {
            _hub = hub ?? throw new ArgumentNullException(nameof(hub));
            _clock = clock ?? UnityInputClock.Instance;
        }

        public void BindKey(UnityEngine.KeyCode key, string actionId, int slot = -1, InputPhase phase = InputPhase.Performed)
        {
            _bindings.Add(new LegacyKeyBinding(key, actionId, slot, phase));
        }

        public void ClearBindings() => _bindings.Clear();

        public void Tick(float deltaTime)
        {
            float time = _clock.Time;

            for (int i = 0; i < _bindings.Count; i++)
            {
                var binding = _bindings[i];
                if (!UnityEngine.Input.GetKeyDown(binding.Key)) continue;

                _hub.Emit(new InputIntent(
                    binding.ActionId,
                    binding.Phase,
                    EntityHandle.Invalid,
                    binding.Slot,
                    time));
            }
        }

        private readonly struct LegacyKeyBinding
        {
            public UnityEngine.KeyCode Key { get; }
            public string ActionId { get; }
            public int Slot { get; }
            public InputPhase Phase { get; }

            public LegacyKeyBinding(UnityEngine.KeyCode key, string actionId, int slot, InputPhase phase)
            {
                Key = key;
                ActionId = actionId;
                Slot = slot;
                Phase = phase;
            }
        }
    }

    /// <summary>输入时钟抽象，便于测试。</summary>
    public interface IInputClock
    {
        float Time { get; }
        float DeltaTime { get; }
    }

    /// <summary>默认 Unity 时钟。</summary>
    public sealed class UnityInputClock : IInputClock
    {
        public static UnityInputClock Instance { get; } = new UnityInputClock();
        public float Time => UnityEngine.Time.time;
        public float DeltaTime => UnityEngine.Time.deltaTime;
    }

    /// <summary>
    /// MonoBehaviour 驱动：在 Update 中 Tick 所有 IInputSource。
    /// </summary>
    public sealed class InputSystemDriver : UnityEngine.MonoBehaviour
    {
        private readonly List<IInputSource> _sources = new();

        public void RegisterSource(IInputSource source)
        {
            if (source != null && !_sources.Contains(source))
                _sources.Add(source);
        }

        public void UnregisterSource(IInputSource source) => _sources.Remove(source);

        private void Update()
        {
            float dt = UnityEngine.Time.deltaTime;
            for (int i = 0; i < _sources.Count; i++)
                _sources[i].Tick(dt);
        }
    }
}
