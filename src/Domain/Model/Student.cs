namespace Domain.Model;

public sealed class Student
{
    public string StudentCode { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string IdType { get; set; } = "C.C";
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly? BirthDate { get; set; }
    public string? UnitCode { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
