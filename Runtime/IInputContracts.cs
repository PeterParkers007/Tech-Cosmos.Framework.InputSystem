namespace TechCosmos.InputSystem.Runtime
{
    /// <summary>
    /// 输入意图消费者。由项目实现，将 Intent 路由到 Targeting、Skill 等系统。
    /// Input 框架不引用任何消费者类型。
    /// </summary>
    public interface IInputIntentHandler
    {
        void HandleIntent(in InputIntent intent);
    }

    /// <summary>
    /// 输入源：从设备/网络/AI 产生 Intent。可由 Unity 适配层实现。
    /// </summary>
    public interface IInputSource
    {
        void Tick(float deltaTime);
    }

    /// <summary>
    /// 输入源向 Hub 推送意图的回调契约。
    /// </summary>
    public interface IInputEmitter
    {
        void Emit(in InputIntent intent);
    }
}
