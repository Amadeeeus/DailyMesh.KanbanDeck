namespace DailyMesh.KanbanDeck.Api.Features.Cards.Create;

/// <summary>
/// Ответ на запрос о создании карточки
/// </summary>
/// <param name="CardId">ID созданной карточки</param>
public sealed record CreateCardResponse(Guid CardId);
