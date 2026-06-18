namespace TechCosmos.InputSystem.Runtime
{
    /// <summary>
    /// 输入门控：在 Intent 分发前拦截（如施法中、UI 打开、过场动画）。
    /// 由项目注册，Input 框架不感知拦截原因。
    /// </summary>
    public interface IInputGate
    {
        bool Allows(in InputIntent intent);
    }
}
