namespace DailyMesh.KanbanDeck.Api.Features.Boards.Create.Entities;

/// <summary>
/// Сущность возвращения записанного Id
/// </summary>
public sealed class CreateBoardResponseEntity
{
    /// <summary>
    /// Id записи
    /// </summary>
    public Guid BoardId { get; set; }
}