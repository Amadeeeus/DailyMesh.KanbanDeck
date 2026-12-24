using DailyMesh.KanbanDeck.Api.Features.Cards.Shared.Domain.Services.Interfaces;
using FastEndpoints;

namespace DailyMesh.KanbanDeck.Api.Features.Cards.Create;

/// <summary>
/// Эндпоинт создания карточки Kanban
/// </summary>
public class CreateCardEndpoint(ICardService service, ILogger<CreateCardEndpoint> logger) : Endpoint<CreateCardRequest, CreateCardResponse, CreateCardMapper>
{
    public override void Configure()
    {
        AllowAnonymous();
        //TODO: после реализации авторизации раскоментировать Roles("Administrators");
        //Permissions("products.create");
        Post("/api/v1/cards/create");

        Summary(s =>
        {
            s.Summary = "Создание карточки Kanban";
            s.Description = "Создание новой карточки Kanban";
            s.Responses[200] = "Успешная операция";
            s.Responses[201] = "Ресурс создан";
            s.Responses[400] = "Ошибка валидации";
            s.Responses[401] = "Нет аутентификации";
            s.Responses[500] = "Серверная ошибка";
        });
    }

    /// <summary>
    /// Создание карточки Kanban
    /// </summary>
    /// <param name="request">Входной запрос создания(Заполненная карточка)</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns></returns>
    public override async Task HandleAsync(CreateCardRequest request, CancellationToken ct)
    {
        var entity = Map.ToEntity(request);

        var responseEntity = await service.CreateCardAsync(entity, ct);
        
        var result = Map.ToCreateCardResponse(responseEntity);
        
        await Send.OkAsync(result, ct);
    }
}