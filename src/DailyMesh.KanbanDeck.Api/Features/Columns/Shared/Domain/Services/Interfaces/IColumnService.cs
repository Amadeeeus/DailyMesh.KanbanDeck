using DailyMesh.KanbanDeck.Api.Features.Columns.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Entities;

namespace DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Domain.Services.Interfaces;

/// <summary>
/// Сервис для работы с методами колонок
/// </summary>
/// <param name="repository">Репозиторий для роботы с БД</param>
public interface IColumnService
{
    /// <summary>
    /// Метод создания записи колонки
    /// </summary>
    /// <param name="column">Сущность колонки</param>
    /// <param name="ct">токен отмены операции</param>
    /// <returns>Id записи колонки в БД</returns>
    Task<CreateColumnResponseEntity> CreateColumnAsync(ColumnEntity column, CancellationToken ct);
}