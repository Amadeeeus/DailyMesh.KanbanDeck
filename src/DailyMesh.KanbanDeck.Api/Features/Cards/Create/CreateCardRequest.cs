using DailyMesh.KanbanDeck.Api.Features.Cards.Create.Entities.Enums;

namespace DailyMesh.KanbanDeck.Api.Features.Cards.Create;

/// <summary>
/// Входной запрос на создание карточки Kanban
/// </summary>
/// <param name="Id">Id карточки</param>
/// <param name="ColumnId">Id колонки карточки</param>
/// <param name="Title">Название карточки</param>
/// <param name="Description">Описание карточки</param>
/// <param name="Position">Позиция карточки</param>
/// <param name="Priority">Приоритет карточки</param>
/// <param name="DueDate">Срок окончания карточки</param>
/// <param name="CompletedAt">Время завершения</param>
/// <param name="IsArchived">Заархивирована ли</param>
/// <param name="ArchivedAt">Когда заархивирована</param>
/// <param name="CreatedAt">Когда создана</param>
/// <param name="UpdatedAt">Когда обновлена</param>
public sealed record CreateCardRequest(
        Guid Id,
        Guid ColumnId,
        string Title,
        string? Description,
        long Position,
        TaskPriority Priority,
        DateTimeOffset? DueDate,
        DateTimeOffset? CompletedAt,
        bool IsArchived,
        DateTimeOffset? ArchivedAt,
        DateTimeOffset? CreatedAt,
        DateTimeOffset? UpdatedAt
    );