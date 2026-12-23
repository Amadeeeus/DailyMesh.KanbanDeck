using DailyMesh.KanbanDeck.Api.Features.Cards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Entities;

namespace DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Infrastructure.Repositories.Implementations;

public interface ICardRepository
{
    /// <summary>
    /// Создание записи карточки в БД
    /// </summary>
    /// <param name="card">Сущность карточки</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns></returns>
    Task<CreateCardResponseEntity> CreateCardAsync(CardEntity card, CancellationToken ct);
}