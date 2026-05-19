using System.Collections.Concurrent;

namespace Aegis.Core.Events;

public sealed class InMemoryAegisEventBus : IAegisEventBus
{
    private readonly ConcurrentQueue<AegisEvent> _recent = new();

    public event EventHandler<AegisEvent>? EventPublished;

    public Task PublishAsync(AegisEvent message, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _recent.Enqueue(message);
        while (_recent.Count > 200 && _recent.TryDequeue(out _))
        {
        }

        EventPublished?.Invoke(this, message);
        return Task.CompletedTask;
    }

    public IReadOnlyList<AegisEvent> Recent(int take = 80)
    {
        return _recent.Reverse().Take(take).ToList();
    }
}
