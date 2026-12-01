using System.ComponentModel.DataAnnotations;

public class AssignTicketRequest
{
    [Required(ErrorMessage = "Укажите исполнителя")]
    [Range(1, int.MaxValue, ErrorMessage = "assigneeUserId: целое > 0")]
    public int? AssigneeUserId { get; set; }
}