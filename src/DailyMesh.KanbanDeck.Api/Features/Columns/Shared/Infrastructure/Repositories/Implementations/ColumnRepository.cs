using DailyMesh.KanbanDeck.Api.Features.Columns.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Infrastructure.Repositories.Interfaces;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Persistence;

namespace DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Infrastructure.Repositories.Implementations;

/// <summary>
/// Репозиторий для записи колонки в БД
/// </summary>
/// <param name="dbContext">Контекст БД</param>
public sealed class ColumnRepository(ApplicationDbContext dbContext) : IColumnRepository
{
    /// <summary>
    /// Метод записи колонки в БД
    /// </summary>
    /// <param name="entity">Сущность колонки</param>
    /// <param name="token">Токен остановки операции</param>
    /// <returns>Сущность, которая возвращает Id записи</returns>
    public async Task<CreateColumnResponseEntity> CreateColumnAsync(ColumnEntity entity, CancellationToken token)
    {
        await dbContext.AddAsync(entity, token);
        await dbContext.SaveChangesAsync(token);
        return new ()
        {
            ColumnId = entity.Id,
        }; 
    }
}