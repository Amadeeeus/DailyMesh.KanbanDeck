using DailyMesh.KanbanDeck.Api.Features.Columns.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Entities;
using FastEndpoints;

namespace DailyMesh.KanbanDeck.Api.Features.Columns.Create;

/// <summary>
/// Маппинг входной и выходной Dto создания карточки
/// </summary>
public class CreateColumnMapper : Mapper<CreateColumnRequest,CreateColumnResponse, ColumnEntity>
{
    /// <summary>
    /// Маппинг входной Dto в сущность колонки
    /// </summary>
    /// <param name="request">Входная Dto колонки</param>
    /// <returns>Сущность колонки</returns>
    public override ColumnEntity ToEntity(CreateColumnRequest request) => new()
    {
        Id = request.Id,
        BoardId =  request.BoardId,
        Name = request.Name,
        Position =   request.Position,
        IsCompletionColumn =  request.IsCompletionColumn,
        CreatedAt = request.CreatedAt,
        UpdatedAt = request.UpdatedAt
    };
    
    /// <summary>
    /// Маппинг ответа из бд в выходную Dto
    /// </summary>
    /// <param name="entity">Ответ из БД</param>
    /// <returns>Выходная Dto</returns>
    public CreateColumnResponse ToCreateColumnResponse(CreateColumnResponseEntity entity) =>
        new(entity.ColumnId);
}