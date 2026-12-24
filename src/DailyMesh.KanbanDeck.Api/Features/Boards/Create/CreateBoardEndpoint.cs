using DailyMesh.KanbanDeck.Api.Features.Boards.Shared.Domain.Services.Interfaces;
using FastEndpoints;

namespace DailyMesh.KanbanDeck.Api.Features.Boards.Create;

/// <summary>
/// Эндпоинт создания доски Kanban
/// </summary>
public class CreateBoardEndpoint(IBoardService service, ILogger<CreateBoardEndpoint> logger) : Endpoint<CreateBoardRequest, CreateBoardResponse, CreateBoardMapper>
{
    public override void Configure()
    {
        AllowAnonymous();
        //TODO: после реализации авторизации раскоментировать Roles("Administrators");
        //Permissions("products.create");
        Post("/api/v1/boards/create");

        Summary(s =>
        {
            s.Summary = "Создание новой доски";
            s.Description = "Метод создания новой доски Kanban";
            s.Responses[200] = "Успешная операция";
            s.Responses[201] = "Ресурс создан";
            s.Responses[400] = "Ошибка валидации";
            s.Responses[401] = "Нет аутентификации";
            s.Responses[500] = "Серверная ошибка";
        });
    }

    /// <summary>
    /// Создание доски Kanban
    /// </summary>
    /// <param name="request">Входной запрос создания доски</param>
    /// <param name="ct">Токен отмены операции</param>
    /// <returns></returns>
    public override async Task HandleAsync(CreateBoardRequest request, CancellationToken ct)
    {
        var entity = Map.ToEntity(request);

        var responseEntity = await service.CreateBoardAsync(entity, ct);
        
        var result = Map.ToCreateBoardResponse(responseEntity);
        
        await Send.OkAsync(result, ct);
    }
}