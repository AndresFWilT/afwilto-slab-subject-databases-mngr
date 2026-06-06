namespace Domain.Model;

public sealed class StagePlayStaff
{
    public int StaffId { get; set; }
    public string PlayId { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string UnitCode { get; set; } = string.Empty;
    public string? RoleId { get; set; }
    public int? TermId { get; set; }
}
