using Microsoft.AspNetCore.Mvc;
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using backend.Extensions;

namespace backend.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize] // Теперь без токена будет 401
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
        return t is null ? NotFound() : Ok(t);
    }

    // POST /api/tickets
 [HttpPost]
[Authorize] // Убедись, что этот атрибут стоит, раз мы берем ID из токена
public IActionResult Create([FromBody] CreateTicketRequest request)
{
    try
    {
        request.Title = (request.Title ?? "").Trim();
        request.Description = (request.Description ?? "").Trim();

        // Получаем ID пользователя из JWT токена
        var currentUserId = User.GetUserId();
        
        if (currentUserId == 0)
        {
            return Problem(statusCode: 401, title: "Не удалось определить пользователя из токена");
        }

        // Передаем ID в сервис
        var created = _service.Create(request, currentUserId);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "CreateTicket failed; siteId={SiteId}; error={Error}",
            request.SiteId ?? 0, ex.GetType().Name);
        return Problem("Не удалось создать заявку");
    }
}

    // PATCH /api/tickets/{id}/assignee
    [HttpPatch("{id:int}/assignee")]
[Authorize(Roles = "Dispatcher")]
public IActionResult Assign(int id, [FromBody] AssignTicketRequest request)
{
    // Валидация теперь автоматическая через DataAnnotations

    // Используем request.AssigneeUserId.Value (или !), так как мы уверены, что там не null
    var updated = _service.Assign(id, request.AssigneeUserId!.Value);

    if (updated is null)
    {
        return Problem(statusCode: 404, title: $"Заявка {id} не найдена");
    }

    return Ok(updated);
}

    // PATCH /api/tickets/{id}/status
    [HttpPatch("{id:int}/status")]
[Authorize] // Убедись, что стоит атрибут
public IActionResult ChangeStatus(int id, [FromBody] ChangeStatusRequest request)
{
    try
    {
        var currentUserId = User.GetUserId();
        if (currentUserId == 0) return Problem(statusCode: 401, title: "Не удалось определить пользователя");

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
    catch (Exception ex)
    {
        _logger.LogError(ex, "ChangeStatus failed; ticketId={Id}; error={Error}", id, ex.GetType().Name);
        return Problem("Не удалось изменить статус заявки");
    }
}
}