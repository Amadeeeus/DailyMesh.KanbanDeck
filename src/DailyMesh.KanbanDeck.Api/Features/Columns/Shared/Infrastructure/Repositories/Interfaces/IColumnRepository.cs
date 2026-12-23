using DailyMesh.KanbanDeck.Api.Features.Columns.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Entities;

namespace DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Infrastructure.Repositories.Interfaces;

public interface IColumnRepository
{
    /// <summary>
    /// Метод записи колонки в БД
    /// </summary>
    /// <param name="entity">Сущность колонки</param>
    /// <param name="token">Токен остановки операции</param>
    /// <returns>Сущность, которая возвращает Id записи</returns>
    Task<CreateColumnResponseEntity> CreateColumnAsync(ColumnEntity entity, CancellationToken token);
}