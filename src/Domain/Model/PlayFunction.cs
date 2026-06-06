namespace Domain.Model;

public sealed class PlayFunction
{
    public int FunctionId { get; set; }
    public string PlayId { get; set; } = string.Empty;
    public int? TheaterId { get; set; }
    public int? ModalityId { get; set; }
    public DateOnly FunctionDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    public int DurationHours => (int)(EndTime - StartTime).TotalHours;
}
