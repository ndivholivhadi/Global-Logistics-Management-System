namespace GlobalLogisticsManagementSystem.DesignPatterns.Events
{
    public interface IEventHandler<TEvent>
    {
        Task HandleAsync(TEvent @event);  
    }
}
