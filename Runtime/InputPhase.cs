namespace TechCosmos.InputSystem.Runtime
{
    /// <summary>输入意图阶段，与具体设备无关。</summary>
    public enum InputPhase
    {
        None = 0,
        Started,
        Performed,
        Canceled
    }
}
