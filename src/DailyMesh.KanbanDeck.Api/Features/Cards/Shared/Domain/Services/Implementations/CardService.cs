using DailyMesh.KanbanDeck.Api.Features.Cards.Create.Entities;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Domain.Services.Interfaces;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Entities;
using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Infrastructure.Repositories.Implementations;

namespace DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Domain.Services.Implementations;

/// <summary>
/// Сервис для действий с карточками
/// </summary>
public class CardService(ICardRepository repository, ILogger<CardService> logger) : ICardService
{
    /// <summary>
    /// Метод сервиса создания карточки в БД
    /// </summary>
    /// <param name="card">Сущность карточки</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns>Id карточки в БД</returns>
    public async Task<CreateCardResponseEntity> CreateCardAsync(CardEntity card, CancellationToken ct)
    {
        var result = await repository.CreateCardAsync(card, ct);

        return result;
    }
}