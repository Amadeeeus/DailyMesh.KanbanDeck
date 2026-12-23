using Confluent.Kafka;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Cashing;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Messaging.Kafka;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Healthchecks;

public static class HealthChecksExtensions
{
    public static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var healthCheckBuilder = services.AddHealthChecks()
            .AddNpgSql(sp => sp.GetRequiredService<NpgsqlDataSource>(),
                name: "postgresql-database",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["ready"],
                timeout: TimeSpan.FromSeconds(5)
            );
        var redisOptions = configuration
                               .GetRequiredSection(RedisOptions.SectionName)
                               .Get<RedisOptions>() ??
                           throw new InvalidOperationException("Redis configuration is missing");

        healthCheckBuilder.AddRedis(
            redisOptions.ConnectionString,
            name: "redis",
            failureStatus: HealthStatus.Unhealthy,
            tags: ["ready"],
            timeout: TimeSpan.FromSeconds(5)
        );

        var kafkaOptions = configuration
                               .GetRequiredSection(KafkaOptions.SectionName)
                               .Get<KafkaOptions>() ??
                           throw new InvalidOperationException("Kafka configuration is missing");

        healthCheckBuilder.AddKafka(
            new ProducerConfig
            {
                BootstrapServers = kafkaOptions.BootstrapServers,
                MessageTimeoutMs = 3000,
            },
            name: "kafka",
            failureStatus: HealthStatus.Unhealthy,
            tags: ["ready"],
            timeout: TimeSpan.FromSeconds(5)
        );

        return services;
    }

    public static WebApplication MapApplicationHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = _ => false
            })
            .AllowAnonymous();

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = check => true
            })
            .AllowAnonymous();

        return app;
    }
}