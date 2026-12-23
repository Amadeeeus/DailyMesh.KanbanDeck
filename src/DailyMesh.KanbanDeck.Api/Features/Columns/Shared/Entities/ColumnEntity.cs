namespace DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Entities;

/// <summary>
/// Сущность колонки
/// </summary>
public sealed class ColumnEntity
{
    
    /// <summary>
    /// Id колонки
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Id доски
    /// </summary>
    public Guid BoardId { get; set; }
    
    /// <summary>
    /// Название колонки
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Позиция колонки
    /// </summary>
    public long Position { get; set; }
    
    /// <summary>
    /// Завершена ли колонка
    /// </summary>
    public bool IsCompletionColumn { get; set; }

    /// <summary>
    /// Когда была создана
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    
    /// <summary>
    /// Когда была удалена
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}