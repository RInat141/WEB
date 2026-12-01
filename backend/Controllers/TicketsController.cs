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
    public IActionResult ChangeStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        // Получаем ID текущего пользователя из токена
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
    
        if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

        // Если пользователь - Инженер, проверяем, его ли это заявка
        if (userRole == "Engineer")
        {
            // Нам нужно достать заявку, чтобы проверить assignee_user_id
            var existingTicket = _service.GetById(id);
            if (existingTicket == null) return NotFound();
        
            // Если инженер пытается изменить ЧУЖУЮ заявку — 403
            if (existingTicket.AssigneeUserId != userId)
            {
                return StatusCode(403, new { error = "Вы можете менять статус только своих заявок" });
            }
        }

        var (ticket, errorCode) = _service.ChangeStatus(id, request.Status ?? "");
        if (errorCode == 404) 
        {
            return Problem(statusCode: 404, title: $"Заявка {id} не найдена");
        }
        if (errorCode == 400) 
        {
            ModelState.AddModelError("status", "Статус: New | InProgress | Closed | Cancelled");
            return ValidationProblem(ModelState);
        }
        if (errorCode == 409) 
        {
            return Problem(statusCode: 409, title: "Нельзя перевести в InProgress без исполнителя"); // или другой текст, который у тебя там был
        }
        return Ok(ticket);
    }
}