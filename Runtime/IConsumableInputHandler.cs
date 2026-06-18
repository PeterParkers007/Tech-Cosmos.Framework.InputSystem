namespace TechCosmos.InputSystem.Runtime
{
    /// <summary>
    /// 可返回是否「消费」Intent 的 Handler。若任一 Consumable Handler 返回 true，后续 Handler 不再调用。
    /// </summary>
    public interface IConsumableInputHandler : IInputIntentHandler
    {
        bool TryHandleIntent(in InputIntent intent);
    }
}
