using Messaging.Shared.Executor;

namespace Messaging.Orders.Logging;

public class LoggingStep(string name) : IMessageExecutionStep
{
    public async Task ExecuteAsync(Func<Task> next, CancellationToken cancellationToken)
    {
        Console.WriteLine($"Step {name} inside message execution");

        await next();
    }
}