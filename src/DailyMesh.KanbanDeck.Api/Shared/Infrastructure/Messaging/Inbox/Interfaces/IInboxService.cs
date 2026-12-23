namespace DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Inbox.Interfaces;

public interface IInboxService
{
    Task<bool> TryRegisterAsync(Guid messageId, string consumerGroup, CancellationToken cancellationToken = default);
}