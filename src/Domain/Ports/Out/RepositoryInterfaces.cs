using Domain.Model;
using Domain.Ports.In;

namespace Domain.Ports.Out;

public interface IPlayRepository
{
    Task<IReadOnlyList<Play>> GetAll();
    Task<Play?> GetById(string playId);
    Task<IReadOnlyList<Play>> GetByEmployeeCode(string employeeCode);
    Task Update(Play play);
}

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAll();
    Task<Student?> GetByCode(string studentCode);
    Task Add(Student student);
    Task<bool> ExistsByCode(string studentCode);
}

public interface IEmployeeRepository
{
    Task<Employee?> GetByEmail(string email);
    Task<Employee?> GetByCode(string employeeCode);
}

public interface IAttendanceRepository
{
    Task<IReadOnlyList<Attendance>> GetByPlayAndFunction(string playId, int functionId);
    Task<bool> HasAttendance(string studentCode, string playId, int functionId);
    Task MarkAttendance(Attendance attendance);
}

public interface IPlayFunctionRepository
{
    Task<IReadOnlyList<PlayFunction>> GetByPlayId(string playId);
    Task<PlayFunction?> GetCurrentFunction(string playId, DateTime now);
}

public interface IStagePlayStaffRepository
{
    Task<IReadOnlyList<StagePlayStaff>> GetByEmployeeCode(string employeeCode);
}

public interface ICharacterStudentRepository
{
    Task<IReadOnlyList<(Student Student, string CharacterName)>> GetStudentsWithCharacterByPlay(string playId);
}

public interface IOrganizationalUnitRepository
{
    Task<OrganizationalUnit?> GetByCode(string unitCode);
    Task<OrganizationalUnit?> GetParentOf(string unitCode);
}

public interface IAcademicTermRepository
{
    Task<string> GetCurrentTermDescription();
}

public interface IEmailService
{
    Task SendAuditionScheduled(Student student, DateTime scheduledAt);
    Task SendCertificate(CertificateData data, byte[] pdfBytes);
}

public interface ICertificateGenerator
{
    Task<byte[]> GenerateCertificate(CertificateData data);
    Task<byte[]> GenerateSettlementReport(SettlementData data);
}

public interface IJwtTokenGenerator
{
    string Generate(string employeeCode, string email);
}
