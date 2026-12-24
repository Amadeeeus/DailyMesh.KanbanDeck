using DailyMesh.KanbanDeck.Api.Features.Boards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Domain.Services.Interfaces;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Infrastructure.Repositories.Interfaces;

namespace DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Domain.Services.Implementations;

/// <summary>
/// Сервис для работы с досками
/// </summary>
public sealed class BoardService(IBoardRepository repository, ILogger<BoardService> logger) : IBoardService
{
    /// <summary>
    /// Метод создания записи доски
    /// </summary>
    /// <param name="entity">Сущность доски</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Id записи доски в БД</returns>
    public async Task<CreateBoardResponseEntity> CreateBoardAsync(BoardEntity entity, CancellationToken ct)
    {
        var result = await repository.CreateBoardAsync(entity, ct);
        return result;
    }
}