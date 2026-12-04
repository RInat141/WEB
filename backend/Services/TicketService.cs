using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _db;

    public TicketService(AppDbContext db)
    {
        _db = db;
    }

public List<TicketResponse> GetAll() =>
    _db.Tickets
        .AsNoTracking()
        .Include(t => t.Site)          // Подгружаем сайт
        .Include(t => t.AssigneeUser)  // Подгружаем исполнителя
        .OrderByDescending(t => t.CreatedAt) // Сортируем: сначала новые
        .ThenByDescending(t => t.Id)
        .Select(t => new TicketResponse
        {
            Id = t.Id,
            Number = t.Number,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            SiteId = t.SiteId,
            SiteName = t.Site != null ? t.Site.Name : null, // Берем имя сайта
            AssigneeUserId = t.AssigneeUserId,
            AssigneeName = t.AssigneeUser != null ? t.AssigneeUser.FullName : null, // Берем имя исполнителя
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        })
        .ToList();
public TicketResponse? GetById(int id)
{
    var t = _db.Tickets
        .AsNoTracking()
        .Include(t => t.Site)
        .Include(t => t.AssigneeUser)
        .FirstOrDefault(t => t.Id == id);
        
    if (t is null) return null;
    
    return new TicketResponse
    {
        Id = t.Id,
        Number = t.Number,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        SiteId = t.SiteId,
        SiteName = t.Site?.Name,
        AssigneeUserId = t.AssigneeUserId,
        AssigneeName = t.AssigneeUser?.FullName,
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt
    };
}

public (TicketResponse? ticket, int? errorCode, string? errorMessage) Create(CreateTicketRequest request, int currentUserId)
{
    // 1. ПРОВЕРКА: Существует ли оборудование (SiteId)
    if (!_db.Sites.Any(s => s.Id == request.SiteId))
    {
        return (null, 400, $"Оборудование с siteId={request.SiteId} не найдено");
    }

    const int maxRetries = 3;
    
    for (int attempt = 1; attempt <= maxRetries; attempt++)
    {
        // Генерируем номер перед каждой попыткой (на случай коллизии)
        var nextId = (_db.Tickets.Max(t => (int?)t.Id) ?? 0) + 1;
        
        var ticket = new Ticket
        {
            Number = $"T-2026-{nextId:D4}",
            Title = request.Title!.Trim(),
            Description = request.Description!.Trim(),
            Status = "New",
            SiteId = request.SiteId!.Value,
            CreatedByUserId = currentUserId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        
        _db.Tickets.Add(ticket);
        
        try
        {
            _db.SaveChanges();
            return (ToResponse(ticket), null, null);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex, "tickets_number_key"))
        {
            // Откатываем изменения для текущей неудачной попытки
            _db.Entry(ticket).State = EntityState.Detached;
            
            // Если это была последняя попытка, пробрасываем ошибку дальше
            if (attempt == maxRetries) throw;
            
            // Иначе цикл повторится, и мы сгенерируем новый nextId
        }
    }
    
    throw new InvalidOperationException("Не удалось создать заявку из-за конфликта номеров");
}

// Вспомогательный метод для проверки, что ошибка именно про уникальный номер
private static bool IsUniqueViolation(DbUpdateException ex, string constraintName)
{
    // В Npgsql код ошибки уникальности — 23505
    // А имя ограничения можно найти в сообщении
    return ex.InnerException is Npgsql.PostgresException pgEx 
           && pgEx.SqlState == "23505" 
           && pgEx.ConstraintName == constraintName;
}

public (TicketResponse? ticket, int? errorCode, string? errorMessage) Assign(int id, int assigneeUserId)
{
    var t = _db.Tickets.Find(id);
    if (t is null) 
        return (null, 404, $"Заявка {id} не найдена");

    // 1. Проверяем, что заявка в статусе New
    if (t.Status != "New")
        return (null, 409, "Назначить исполнителя можно только для заявки в статусе «Новая»");

    // 2. Проверяем, что пользователь существует
    var assignee = _db.Users.Find(assigneeUserId);
    if (assignee is null)
        return (null, 400, "Пользователь не найден");

    // 3. Проверяем, что пользователь — инженер
    if (assignee.Role != "Engineer")
        return (null, 400, "Пользователь не является инженером");

    // Назначаем
    t.AssigneeUserId = assigneeUserId;
    t.UpdatedAt = DateTime.UtcNow;
    _db.SaveChanges();
    
    return (ToResponse(t), null, null);
}

    public (TicketResponse? ticket, int? errorCode, string? errorMessage) ChangeStatus(int id, string status, int currentUserId)
{
    var t = _db.Tickets.Find(id);
    if (t is null) return (null, 404, $"Заявка {id} не найдена");

    var allowed = new[] { "New", "InProgress", "Closed", "Cancelled" };
    if (!allowed.Contains(status)) return (null, 400, "Недопустимый код статуса");

    // 1. Проверяем, разрешен ли такой переход статусов
    var transition = (t.Status, status) switch
    {
        ("New", "InProgress") => Transition.AllowedForAssignee,
        ("InProgress", "Closed") => Transition.AllowedForAssignee,
        ("New", "Cancelled") => Transition.AllowedForCreatorOrDispatcher,
        _ => Transition.Forbidden, // Сюда попадут запрещенные переходы (например, Closed -> New)
    };

    if (transition == Transition.Forbidden)
        return (null, 409, $"Недопустимый переход: {t.Status} → {status}");

    // 2. Проверяем права (кто меняет)
    if (transition == Transition.AllowedForAssignee && t.AssigneeUserId != currentUserId)
        return (null, 403, "Нет прав на изменение этой заявки (вы не назначены исполнителем)");

    if (transition == Transition.AllowedForCreatorOrDispatcher)
    {
        var user = _db.Users.Find(currentUserId);
        if (user?.Role != "Dispatcher" && t.CreatedByUserId != currentUserId)
            return (null, 403, "Отменить может только автор заявки или диспетчер");
    }

    // Дополнительно: в работу нельзя без исполнителя
    if (status == "InProgress" && t.AssigneeUserId is null)
        return (null, 409, "Нельзя перевести в InProgress без исполнителя");

    t.Status = status;
    t.UpdatedAt = DateTime.UtcNow;
    _db.SaveChanges();

    return (ToResponse(t), null, null);
}

// Добавь этот enum в конец файла TicketService.cs (внутри namespace, но вне класса)
public enum Transition
{
    AllowedForAssignee,
    AllowedForCreatorOrDispatcher,
    Forbidden
}

    private static TicketResponse ToResponse(Ticket t) => new()
    {
        Id = t.Id,
        Number = t.Number,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        SiteId = t.SiteId,
        AssigneeUserId = t.AssigneeUserId,
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt
    };
}