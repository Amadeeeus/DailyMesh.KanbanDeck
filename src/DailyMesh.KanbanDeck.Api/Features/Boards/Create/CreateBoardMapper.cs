using DailyMesh.KanbanDeck.Api.Features.Boards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Features.Columns.Create.Entities;
using FastEndpoints;

namespace DailyMesh.KanbanDeck.Api.Features.Boards.Create;

/// <summary>
/// Маппинг входной и выходной Dto создания доски
/// </summary>
public class CreateBoardMapper : Mapper<CreateBoardRequest,CreateBoardResponse, BoardEntity>
{
    /// <summary>
    /// Маппинг входной Dto в сущность 
    /// </summary>
    /// <param name="request">Входная Dto</param>
    /// <returns>Сущность доски</returns>
    public override BoardEntity ToEntity(CreateBoardRequest request) => new()
    {
        Id = request.Id,
        OwnerId = request.OwnerId,
        Description =  request.Description,
        IsArchived = request.IsArchived,
        ArchivedAt = request.ArchivedAt,
        CreatedAt = request.CreatedAt,
        UpdatedAt = request.UpdatedAt
    };

    /// <summary>
    /// Маппинг ответа из бд в выходную Dto
    /// </summary>
    /// <param name="entity">Ответ из БД</param>
    /// <returns>Выходная Dto</returns>
    public CreateBoardResponse ToCreateBoardResponse(CreateBoardResponseEntity entity) =>
        new(entity.BoardId);
}