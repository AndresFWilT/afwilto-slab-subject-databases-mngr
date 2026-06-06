using Domain.Model;

namespace Domain.Ports.In;

// ── Command records ────────────────────────────────────────────────────────────

public sealed record RegisterStudentCommand(
    string StudentCode, string IdNumber, string IdType,
    string FirstName, string LastName, string Email,
    DateOnly? BirthDate, string UnitCode);

public sealed record MarkAttendanceCommand(string StudentCode, string PlayId, int FunctionId);
public sealed record BulkAttendanceCommand(string PlayId, int FunctionId);

// ── Result records ─────────────────────────────────────────────────────────────

public sealed record AuthResult(string Token, string EmployeeCode, string FullName, string Email);

public sealed record StudentAttendanceStatus(
    string StudentCode, string FullName, string Email, string UnitName, bool HasAttended);

public sealed record SettlementEntry(
    string StudentCode, string FullName, string Email,
    int SessionCount, int TotalHours, string TermDescription);

public sealed record SettlementData(
    string PlayId, string PlayTitle, string EmployeeName, string EmployeeIdNumber,
    string FacultyName, DateOnly StartDate, DateOnly EndDate,
    IReadOnlyList<SettlementEntry> Entries);

public sealed record CertificateData(
    string StudentName, string StudentCode, string PlayTitle,
    string DirectorName, string DirectorIdNumber, string FacultyName,
    string CharacterName, string TermDescription, string StudentEmail);

// ── Use case interfaces ────────────────────────────────────────────────────────

public interface IListPlaysUseCase
{
    Task<IReadOnlyList<Play>> Execute();
}

public interface IGetPlayDetailUseCase
{
    Task<Play> Execute(string playId);
}

public interface IGetPlayFunctionsUseCase
{
    Task<IReadOnlyList<PlayFunction>> Execute(string playId);
}

public interface IListStudentsUseCase
{
    Task<IReadOnlyList<Student>> Execute();
}

public interface IRegisterStudentUseCase
{
    Task Execute(RegisterStudentCommand command);
}

public interface IAuthenticateEmployeeUseCase
{
    Task<AuthResult> Execute(string email, string password);
}

public interface IGetPlayAttendanceUseCase
{
    Task<IReadOnlyList<StudentAttendanceStatus>> Execute(string playId);
}

public interface IMarkAttendanceUseCase
{
    Task Execute(MarkAttendanceCommand command);
}

public interface IMarkBulkAttendanceUseCase
{
    Task Execute(BulkAttendanceCommand command);
}

public interface IGetSettlementUseCase
{
    Task<SettlementData> Execute(string playId);
}

public interface IGetTeacherPlaysUseCase
{
    Task<IReadOnlyList<Play>> Execute(string employeeCode);
}

public interface IIssueCertificatesForPlayUseCase
{
    Task Execute(string playId);
}

public interface IIssueCertificateForStudentUseCase
{
    Task Execute(string playId, string studentCode);
}
