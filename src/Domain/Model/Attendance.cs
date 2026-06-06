namespace Domain.Model;

public sealed class Attendance
{
    public int AttendanceId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string PlayId { get; set; } = string.Empty;
    public int FunctionId { get; set; }
    public DateTimeOffset MarkedAt { get; set; }
}
