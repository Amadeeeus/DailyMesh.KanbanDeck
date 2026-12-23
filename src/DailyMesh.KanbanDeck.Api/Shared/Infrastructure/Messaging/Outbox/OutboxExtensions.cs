using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Outbox.Implementations;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Outbox.Interfaces;

namespace DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Outbox;

public static class OutboxExtensions
{
    public static IServiceCollection AddOutbox(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions<OutboxOptions>()
            .Bind(configuration
                .GetSection(OutboxOptions.SectionName))
            .Validate(x => x.BatchSize > 0)
            .Validate(x => x.PollingInterval > 0)
            .ValidateOnStart();

        services.AddScoped<IOutboxService, OutboxService>();

        if (configuration.GetValue<bool>("Outbox:Enabled"))
        {
            services.AddHostedService<OutboxProcessor>();
        }

        return services;
    }
}