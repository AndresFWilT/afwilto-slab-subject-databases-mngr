namespace Domain.Model;

public sealed class Play
{
    public string PlayId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int? PlayTypeId { get; set; }
    public int? PlaywrightId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
