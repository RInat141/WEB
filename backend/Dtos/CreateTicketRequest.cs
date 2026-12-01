using System.ComponentModel.DataAnnotations;

public class CreateTicketRequest
{
    [Required(ErrorMessage = "Заголовок обязателен")]
    [StringLength(80, MinimumLength = 5, ErrorMessage = "Заголовок: 5–80 символов")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "Оборудование обязательно")]
    [Range(1, int.MaxValue, ErrorMessage = "siteId: целое > 0")]
    public int? SiteId { get; set; }

    [Required(ErrorMessage = "Описание обязательно")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Описание: 10–500 символов")]
    public string? Description { get; set; }
}