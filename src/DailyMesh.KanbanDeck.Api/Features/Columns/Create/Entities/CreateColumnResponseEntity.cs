namespace DailyMesh.KanbanDeck.Api.Features.Columns.Create.Entities;

/// <summary>
/// Сущность возвращения записанного Id
/// </summary>
public sealed class CreateColumnResponseEntity
{
    /// <summary>
    /// Id записи
    /// </summary>
    public Guid ColumnId { get; set; }
}