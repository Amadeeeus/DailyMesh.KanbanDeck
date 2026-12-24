using DailyMesh.KanbanDeck.Api.Features.Boards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Features.Columns.Create.Entities;

namespace DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Domain.Services.Interfaces;

public interface IBoardService
{
    /// <summary>
    /// Метод создания записи доски
    /// </summary>
    /// <param name="entity">Сущность доски</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Id записи доски в БД</returns>
    Task<CreateBoardResponseEntity> CreateBoardAsync(BoardEntity entity, CancellationToken ct);
}