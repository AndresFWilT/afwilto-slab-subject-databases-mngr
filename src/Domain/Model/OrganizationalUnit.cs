namespace Domain.Model;

public sealed class OrganizationalUnit
{
    public string UnitCode { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public string? ParentUnitCode { get; set; }
}
