namespace Messaging.Shared.Executor;

public interface IMessageExecutionStep
{
    public Task ExecuteAsync(Func<Task> next, CancellationToken cancellationToken);
}