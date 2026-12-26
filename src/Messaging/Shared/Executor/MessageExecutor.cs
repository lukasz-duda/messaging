namespace Messaging.Shared.Executor;

public class MessageExecutor() : IMessageExecutor
{
    public async Task ExecuteAsync(Func<Task> handle, CancellationToken cancellationToken)
    {
        await handle();
    }
}