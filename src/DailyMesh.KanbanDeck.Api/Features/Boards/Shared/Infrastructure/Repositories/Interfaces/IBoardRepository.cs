using DailyMesh.KanbanDeck.Api.Features.Boards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Entities;

namespace DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Infrastructure.Repositories.Interfaces;

public interface IBoardRepository
{
    /// <summary>
    /// Метод для записи доски в БД
    /// </summary>
    /// <param name="entity">Сущность доски</param>
    /// <param name="ct">токен отмены операции</param>
    /// <returns>id записи доски в БД</returns>
    Task<CreateBoardResponseEntity> CreateBoardAsync(BoardEntity entity, CancellationToken ct);
}