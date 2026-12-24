using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Domain.Services.Implementations;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Domain.Services.Interfaces;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Infrastructure.Repositories.Implementations;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Infrastructure.Repositories.Interfaces;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Domain.Services.Implementations;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Domain.Services.Interfaces;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Infrastructure.Repositories.Implementations;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Domain.Services.Implementations;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Domain.Services.Interfaces;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Infrastructure.Repositories.Implementations;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Infrastructure.Repositories.Interfaces;

namespace DailyMesh.KanbanDeck.Api.Shared.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddKanbanDependencies(this IServiceCollection services)
    {
        services.AddScoped<IBoardService, BoardService>();
        services.AddScoped<IColumnService, ColumnService>();
        services.AddScoped<ICardService, CardService>();

        services.AddScoped<IBoardRepository, BoardRepository>();
        services.AddScoped<IColumnRepository, ColumnRepository>();
        services.AddScoped<ICardRepository, CardRepository>();
        
        return services;
    }
}