using backend.Dtos;

namespace backend.Services;

public interface ITicketService
{
    List<TicketResponse> GetAll();
    TicketResponse? GetById(int id);
    (TicketResponse? ticket, int? errorCode, string? errorMessage) Create(CreateTicketRequest request, int currentUserId);
    (TicketResponse? ticket, int? errorCode, string? errorMessage) Assign(int id, int assigneeUserId);
    (TicketResponse? ticket, int? errorCode, string? errorMessage) ChangeStatus(int id, string status, int currentUserId);
}