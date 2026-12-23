namespace DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Entities;

/// <summary>
/// Сущность доски
/// </summary>
public sealed class BoardEntity
{
    /// <summary>
    /// Id доски
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Id владельца доски
    /// </summary>
    public Guid OwnerId { get; set; }
    
    /// <summary>
    /// Описание доски
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// В архиве ли
    /// </summary>
    public bool IsArchived { get; set; }
    
    /// <summary>
    /// Когда была заархивирована
    /// </summary>
    public DateTimeOffset? ArchivedAt { get; set; }
    
    /// <summary>
    /// Когда была создана
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }
    
    /// <summary>
    /// Когда обновлялась
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}