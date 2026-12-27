namespace Messaging.Shared.Executor;

public class MessageExecutor(IEnumerable<IMessageExecutionStep> executionSteps) : IMessageExecutor
{
    public async Task ExecuteAsync(Func<Task> handle, CancellationToken cancellationToken)
    { 
        // Begin transaction.
        await handle();
        await ExecuteStepsAsync(cancellationToken);
    }

    private async Task ExecuteStepsAsync(CancellationToken cancellationToken)
    {
        var pipeline = () => Task.CompletedTask;

        foreach (var step in executionSteps.Reverse())
        {
            var nextStep = pipeline;
            pipeline = () => step.ExecuteAsync(next: nextStep, cancellationToken);
        }

        await pipeline();
    }
}