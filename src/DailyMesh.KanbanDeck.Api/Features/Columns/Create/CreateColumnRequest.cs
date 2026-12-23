
namespace DailyMesh.KanbanDeck.Api.Features.Columns.Create;

/// <summary>
/// Входной запрос на создание колонки Kanban
/// </summary>
/// <param name="Id">Id колонки</param>
/// <param name="BoardId">Id доски</param>
/// <param name="Name">Название колонки</param>
/// <param name="Position">Позиция колонки</param>
/// <param name="IsCompletionColumn">Завершена ли колонка</param>
/// <param name="CreatedAt">Когда была создана</param>
/// <param name="UpdatedAt">Когда была удалена</param>
public sealed record CreateColumnRequest(
        Guid Id,
        Guid BoardId,
        string Name,
        long Position,
        bool IsCompletionColumn,
        DateTimeOffset CreatedAt,
        DateTimeOffset? UpdatedAt
    );