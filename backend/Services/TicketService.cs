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
            Status = t.Status.Code,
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
        Status = t.Status.Code,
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

    // 2. Находим ID статуса "New" в справочнике (чтобы не хардкодить 1)
    var newStatusId = _db.TicketStatuses.First(s => s.Code == "New").Id;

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
            
            // ИСПРАВЛЕНО: используем найденный ID
            StatusId = newStatusId, 
            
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
    // 1. Ищем заявку и сразу подгружаем её статус (Include)
    var t = _db.Tickets
        .Include(x => x.Status) // <-- Важно: подгружаем данные справочника статусов
        .FirstOrDefault(x => x.Id == id);
        
    if (t is null) 
        return (null, 404, $"Заявка {id} не найдена");

    // 2. Проверяем статус. Теперь это не строка, а объект Status с полем Code
    if (t.Status.Code != "New")
        return (null, 409, "Назначить исполнителя можно только для заявки в статусе «Новая»");

    // 3. Ищем пользователя и подгружаем его роль
    var assignee = _db.Users
        .Include(u => u.Role) // <-- Важно: подгружаем данные справочника ролей
        .FirstOrDefault(u => u.Id == assigneeUserId);

    if (assignee is null)
        return (null, 400, "Пользователь не найден");

    // 4. Проверяем роль. Теперь это тоже объект с полем Code
    if (assignee.Role.Code != "Engineer")
        return (null, 400, "Пользователь не является инженером");

    // Назначаем
    t.AssigneeUserId = assigneeUserId;
    t.UpdatedAt = DateTime.UtcNow;
    _db.SaveChanges();
    
    return (ToResponse(t), null, null);
}

public (TicketResponse? ticket, int? errorCode, string? errorMessage) ChangeStatus(int id, string status, int currentUserId)
{
    // 1. Ищем заявку и подгружаем её текущий статус
    var t = _db.Tickets
        .Include(x => x.Status) 
        .FirstOrDefault(x => x.Id == id);
        
    if (t is null) 
        return (null, 404, $"Заявка {id} не найдена");

    // 2. Ищем в справочнике новый статус, чтобы получить его ID и проверить, что он вообще существует
    var targetStatus = _db.TicketStatuses.FirstOrDefault(s => s.Code == status);
    if (targetStatus is null) 
        return (null, 400, "Недопустимый код статуса");

    // 3. Проверяем, разрешен ли такой переход статусов (используем строку t.Status.Code)
    var transition = (t.Status.Code, status) switch
    {
        ("New", "InProgress") => Transition.AllowedForAssignee,
        ("InProgress", "Closed") => Transition.AllowedForAssignee,
        ("New", "Cancelled") => Transition.AllowedForCreatorOrDispatcher,
        _ => Transition.Forbidden,
    };

    if (transition == Transition.Forbidden)
        return (null, 409, $"Недопустимый переход: {t.Status.Code} → {status}");

    // 4. Проверяем права (кто меняет)
    if (transition == Transition.AllowedForAssignee && t.AssigneeUserId != currentUserId)
        return (null, 403, "Нет прав на изменение этой заявки (вы не назначены исполнителем)");

    if (transition == Transition.AllowedForCreatorOrDispatcher)
    {
        // Подгружаем роль пользователя, чтобы проверить, диспетчер ли он
        var user = _db.Users.Include(u => u.Role).FirstOrDefault(u => u.Id == currentUserId);
        
        if (user?.Role.Code != "Dispatcher" && t.CreatedByUserId != currentUserId)
            return (null, 403, "Отменить может только автор заявки или диспетчер");
    }

    // 5. Дополнительно: в работу нельзя без исполнителя
    if (status == "InProgress" && t.AssigneeUserId is null)
        return (null, 409, "Нельзя перевести в InProgress без исполнителя");

    // 6. ПРИСВАИВАЕМ ID НОВОГО СТАТУСА (вместо строки)
    t.StatusId = targetStatus.Id; 
    t.UpdatedAt = DateTime.UtcNow;
    _db.SaveChanges();

    return (ToResponse(t), null, null);
}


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
    
    // Берем код из справочника (если статус был подгружен)
    Status = t.Status?.Code ?? "Unknown", 
    
    SiteId = t.SiteId,
    SiteName = t.Site?.Name, // Если подгружали Site
    
    AssigneeUserId = t.AssigneeUserId,
    AssigneeName = t.AssigneeUser?.FullName, // Если подгружали AssigneeUser
    
    CreatedAt = t.CreatedAt,
    UpdatedAt = t.UpdatedAt
};
}