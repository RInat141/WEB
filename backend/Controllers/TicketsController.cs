using Microsoft.AspNetCore.Mvc;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using backend.Extensions;

namespace backend.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize] // Глобально для всего контроллера
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ITicketService service, ILogger<TicketsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // GET /api/tickets
    [HttpGet]
    public IActionResult GetAll() => Ok(_service.GetAll());

    // GET /api/tickets/{id}
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var t = _service.GetById(id);
        return t is null 
            ? Problem(statusCode: 404, title: $"Заявка {id} не найдена") 
            : Ok(t);
    }

    // POST /api/tickets
    [HttpPost]
    public IActionResult Create([FromBody] CreateTicketRequest request)
    {
        request.Title = (request.Title ?? "").Trim();
        request.Description = (request.Description ?? "").Trim();

        // Получаем ID пользователя из JWT токена
        var currentUserId = User.GetUserId();
        
        if (currentUserId == 0)
            return Problem(statusCode: 401, title: "Не удалось определить пользователя из токена");

        // Передаем ID в сервис. Если тут будет ошибка БД, её перехватит глобальный UseExceptionHandler
        var created = _service.Create(request, currentUserId);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PATCH /api/tickets/{id}/assignee
[HttpPatch("{id:int}/assignee")]
[Authorize(Roles = "Dispatcher")] // Уже проверяет, что ты диспетчер
public IActionResult Assign(int id, [FromBody] AssignTicketRequest request)
{
    // Валидация на null автоматическая через DataAnnotations
    var (ticket, errorCode, errorMessage) = _service.Assign(id, request.AssigneeUserId!.Value);

    return errorCode switch
    {
        null => Ok(ticket),
        400 => Problem(statusCode: 400, title: errorMessage),
        403 => Problem(statusCode: 403, title: errorMessage),
        404 => Problem(statusCode: 404, title: errorMessage),
        409 => Problem(statusCode: 409, title: errorMessage),
        _ => Problem(statusCode: 500, title: "Не удалось назначить исполнителя"),
    };
}

    // PATCH /api/tickets/{id}/status
    [HttpPatch("{id:int}/status")]
    public IActionResult ChangeStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        var currentUserId = User.GetUserId();
        if (currentUserId == 0) 
            return Problem(statusCode: 401, title: "Не удалось определить пользователя");

        var (ticket, errorCode, errorMessage) = _service.ChangeStatus(id, request.Status ?? "", currentUserId);

        return errorCode switch
        {
            null => Ok(ticket),
            403 => Problem(statusCode: 403, title: errorMessage),
            404 => Problem(statusCode: 404, title: errorMessage),
            400 => Problem(statusCode: 400, title: errorMessage),
            409 => Problem(statusCode: 409, title: errorMessage),
            _ => Problem(statusCode: 500, title: "Не удалось обработать запрос"),
        };
    }
}