using DailyMesh.KanbanDeck.Api.Features.Cards.Create.Entities.Enums;
using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Entities;

namespace DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Entities;

/// <summary>
/// Сущность карточки
/// </summary>
public sealed class CardEntity
{
    /// <summary>
    /// Id карточки
    /// </summary>
    public Guid Id { get; init; }
    
    /// <summary>
    /// Id колонки карточки
    /// </summary>
    public Guid ColumnId { get; init; }

    public ColumnEntity Column { get; private set; } = null!;

    /// <summary>
    /// Название карточки
    /// </summary>
    public string Title { get; init; } = string.Empty;
    
    /// <summary>
    /// Описание карточки
    /// </summary>
    public string? Description { get; init; }
    
    /// <summary>
    /// Позиция карточки
    /// </summary>
    public long Position { get; init; }
    
    /// <summary>
    /// Приоритет карточки
    /// </summary>
    public TaskPriority Priority { get; init; }
    
    /// <summary>
    /// Срок окончания карточки
    /// </summary>
    public DateTimeOffset? DueDate { get; init; }
    
    /// <summary>
    /// Время завершения
    /// </summary>
    public DateTimeOffset? CompletedAt { get; init; }
    
    /// <summary>
    /// Заархивирована ли
    /// </summary>
    public bool IsArchived { get; init; }
    
    /// <summary>
    /// Когда заархивирована
    /// </summary>
    public DateTimeOffset? ArchivedAt { get; init; }
    
    /// <summary>
    /// Когда создана
    /// </summary>
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    
    /// <summary>
    /// Когда обновлена
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; init; }
}