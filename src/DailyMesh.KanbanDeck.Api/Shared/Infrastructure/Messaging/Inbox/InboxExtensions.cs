using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Inbox.Implementations;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Inbox.Interfaces;

namespace DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Inbox;

public static class InboxExtensions
{
    public static IServiceCollection AddInboxServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IInboxService, InboxService>();

        return services;
    }
}