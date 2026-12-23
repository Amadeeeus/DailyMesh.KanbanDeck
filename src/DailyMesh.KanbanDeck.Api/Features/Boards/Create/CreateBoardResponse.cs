namespace DailyMesh.KanbanDeck.Api.Features.Boards.Create;

/// <summary>
/// Ответ на запрос о создании доски
/// </summary>
/// <param name="BoardId">ID созданной доски</param>
public sealed record CreateBoardResponse(Guid BoardId);
