namespace Aegis.Core.Events;

public interface IAegisEventBus
{
    event EventHandler<AegisEvent>? EventPublished;
    Task PublishAsync(AegisEvent message, CancellationToken cancellationToken = default);
    IReadOnlyList<AegisEvent> Recent(int take = 80);
}
