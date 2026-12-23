namespace DailyMesh.KanbanDeck.Api.Features.Cards.Create.Entities;

/// <summary>
/// Сущность получаемая из БД при создании карточки
/// </summary>
public class CreateCardResponseEntity
{
    public Guid CardId { get; set; }
}