using DailyMesh.KanbanDeck.Api.Features.Cards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Shared.Infrastructure.Persistence;

namespace DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Infrastructure.Repositories.Implementations;

/// <summary>
/// Методы для работы с БД для карточек
/// </summary>
public class CardRepository(ApplicationDbContext context, ILogger<CardRepository> logger) : ICardRepository
{
    /// <summary>
    /// Создание записи карточки в БД
    /// </summary>
    /// <param name="card">Сущность карточки</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns></returns>
    public async Task<CreateCardResponseEntity> CreateCardAsync(CardEntity card, CancellationToken ct)
    {
        await context.AddAsync(card, ct);
        await context.SaveChangesAsync(ct);

        return new CreateCardResponseEntity
        {
            CardId = card.Id
        };
    }
}