namespace DailyMesh.KanbanDeck.Api.Features.Columns.Create;

/// <summary>
/// Ответ на запрос о создании колонки
/// </summary>
/// <param name="ColumnId">ID созданной колонки</param>
public sealed record CreateColumnResponse(Guid ColumnId);
