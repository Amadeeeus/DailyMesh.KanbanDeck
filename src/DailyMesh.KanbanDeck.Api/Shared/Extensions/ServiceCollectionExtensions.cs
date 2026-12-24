using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Domain.Services.Implementations;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Domain.Services.Interfaces;
using DailyMesh.KanbanDeck.Api.Shared.Exceptions;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Authentification;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Cashing;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Healthchecks;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Inbox;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Kafka;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Outbox;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Observability;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Persistence;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Resilience;
using FastEndpoints;
using FastEndpoints.Swagger;

namespace DailyMesh.KanbanDeck.Api.Shared.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddFastEndpoints();
        services.SwaggerDocument();

        services.AddDatabase(configuration);
        services.AddCashing(configuration);
        services.AddKafkaMessaging(configuration);
        services.AddInboxServices(configuration);
        services.AddAuthentificationJwt(configuration);
        services.AddHealthChecks(configuration);
        services.AddApplicationTelemetry(configuration);
        services.AddApplicationHttpResilience(configuration);
        services.AddOutbox(configuration);
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddKanbanDependencies();
        
        return services;
    }
}