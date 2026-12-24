using DailyMesh.KanbanDeck.Api.Features.Columns.Shared.Domain.Services.Interfaces;
using FastEndpoints;

namespace DailyMesh.KanbanDeck.Api.Features.Columns.Create;

/// <summary>
/// Эндпоинт создания колонки в доске Kanban
/// </summary>
public class CreateColumnEndpoint(IColumnService service, ILogger<CreateColumnEndpoint> logger) : Endpoint<CreateColumnRequest, CreateColumnResponse, CreateColumnMapper>
{
    public override void Configure()
    {
        AllowAnonymous();
        //TODO: после реализации авторизации раскоментировать Roles("Administrators");
        Permissions("products.create");
        Post("/api/v1/columns/create");

        Summary(s =>
        {
            s.Summary = "Создание новой колонки на доске";
            s.Description = "Метод создания новой колонки на доске Kanban";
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
    /// <param name="request">Входной запрос создания колонки в доске</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns></returns>
    public override async Task HandleAsync(CreateColumnRequest request, CancellationToken ct)
    {
        var entity = Map.ToEntity(request);

        var responseEntity = await service.CreateColumnAsync(entity, ct);
        
        var result = Map.ToCreateColumnResponse(responseEntity);
        
        await Send.OkAsync(result, ct);
    }
}