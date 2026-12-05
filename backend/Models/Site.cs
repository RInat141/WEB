namespace backend.Models;

public class Site
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public short KindId { get; set; }
    public SiteKind Kind { get; set; } = null!;
    public string Serial { get; set; } = string.Empty;
}