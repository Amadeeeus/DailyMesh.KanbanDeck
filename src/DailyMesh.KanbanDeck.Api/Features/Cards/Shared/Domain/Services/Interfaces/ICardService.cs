using DailyMesh.KanbanDeck.Api.Features.Cards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Entities;

namespace DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Domain.Services.Interfaces;

public interface ICardService
{
    /// <summary>
    /// Метод сервиса создания карточки в БД
    /// </summary>
    /// <param name="card">Сущность карточки</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Id карточки в БД</returns>
    Task<CreateCardResponseEntity> CreateCardAsync(CardEntity card, CancellationToken ct);
}