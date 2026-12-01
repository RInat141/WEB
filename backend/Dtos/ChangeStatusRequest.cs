using System.ComponentModel.DataAnnotations;

public class ChangeStatusRequest
{
    [Required(ErrorMessage = "Укажите статус")]
    [AllowedValues("New", "InProgress", "Closed", "Cancelled",
        ErrorMessage = "status: New | InProgress | Closed | Cancelled")]
    public string? Status { get; set; }
}