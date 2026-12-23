using DailyMesh.KanbanDeck.Api.Features.Cards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Entities;
using FastEndpoints;

namespace DailyMesh.KanbanDeck.Api.Features.Cards.Create;

/// <summary>
/// Маппинг входной и выходной Dto создания карточки
/// </summary>
public class CreateCardMapper : Mapper<CreateCardRequest,CreateCardResponse, CardEntity>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public override CardEntity ToEntity(CreateCardRequest request) => new()
    {
        Id = request.Id,
        ColumnId =  request.ColumnId,
        Title =   request.Title,
        Description =  request.Description,
        Position =   request.Position,
        Priority =  request.Priority,
        DueDate =   request.DueDate,
        CompletedAt =   request.CompletedAt,
        IsArchived =   request.IsArchived,
        ArchivedAt =    request.ArchivedAt,
        CreatedAt = request.CreatedAt,
        UpdatedAt = request.UpdatedAt
    };

    public CreateCardResponse ToCreateCardResponse(CreateCardResponseEntity entity) =>
        new(entity.CardId);
}