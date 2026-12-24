using DailyMesh.KanbanDeck.Api.Features.Columns.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Domain.Services.Interfaces;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Infrastructure.Repositories.Interfaces;

namespace DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Domain.Services.Implementations;

/// <summary>
/// Сервис для работы с методами колонок
/// </summary>
/// <param name="repository">Репозиторий для роботы с БД</param>
public sealed class ColumnService(IColumnRepository repository) : IColumnService
{
    /// <summary>
    /// Метод создания записи колонки
    /// </summary>
    /// <param name="column">Сущность колонки</param>
    /// <param name="ct">токен отмены операции</param>
    /// <returns>Id записи колонки в БД</returns>
    public async Task<CreateColumnResponseEntity> CreateColumnAsync(ColumnEntity column, CancellationToken ct)
    {
        var result = await repository.CreateColumnAsync(column, ct);
        return result;
    }
}