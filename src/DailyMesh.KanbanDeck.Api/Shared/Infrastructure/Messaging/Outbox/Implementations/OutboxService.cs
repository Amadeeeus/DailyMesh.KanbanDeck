using System.Text.Json;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Outbox.Interfaces;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Persistence;

namespace DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Outbox.Implementations;

public class OutboxService(ApplicationDbContext context) : IOutboxService
{
    public void Add<TMessage>(string topic, string key, TMessage message)
    {
        var outboxMessage = new OutboxMessage
        {
            Topic = topic,
            Key = key,
            Payload = JsonSerializer.Serialize(message)
        };

        context.OutboxMessages.Add(outboxMessage);
    }
}