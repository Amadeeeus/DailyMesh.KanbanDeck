using DailyMesh.KanbanDeck.Api.Features.Boards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Infrastructure.Repositories.Interfaces;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Persistence;

namespace DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Infrastructure.Repositories.Implementations;

/// <summary>
/// Репозиторий для работы с досками в БД 
/// </summary>
public sealed class BoardRepository(ApplicationDbContext context, ILogger<BoardRepository> logger) : IBoardRepository
{
    /// <summary>
    /// Метод для записи доски в БД
    /// </summary>
    /// <param name="entity">Сущность доски</param>
    /// <param name="ct">токен отмены операции</param>
    /// <returns>id записи доски в БД</returns>
    public async Task<CreateBoardResponseEntity> CreateBoardAsync(BoardEntity entity, CancellationToken ct)
    {
        await context.AddAsync(entity, ct);
        await context.SaveChangesAsync(ct);
        return new CreateBoardResponseEntity
        {
            BoardId = entity.Id,
        };
    }
}