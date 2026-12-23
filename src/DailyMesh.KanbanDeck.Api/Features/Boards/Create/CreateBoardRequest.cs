namespace DailyMesh.KanbanDeck.Api.Features.Boards.Create;

/// <summary>
/// Входной запрос создания доски Kanban
/// </summary>
/// <param name="Id">Id доски</param>
/// <param name="OwnerId">Id владельца доски</param>
/// <param name="Description">Описание доски</param>
/// <param name="IsArchived">В архиве ли</param>
/// <param name="ArchivedAt">Когда была заархивирована</param>
/// <param name="CreatedAt">Когда была создана</param>
/// <param name="UpdatedAt">Когда обновлялась</param>
public sealed record CreateBoardRequest(
        Guid Id,
        Guid OwnerId,
        string? Description,
        bool IsArchived,
        DateTimeOffset? ArchivedAt,
        DateTimeOffset CreatedAt,
        DateTimeOffset? UpdatedAt
    );