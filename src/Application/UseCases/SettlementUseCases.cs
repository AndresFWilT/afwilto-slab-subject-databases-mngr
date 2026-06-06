using Domain.Errors;
using Domain.Ports.In;
using Domain.Ports.Out;

namespace Application.UseCases;

public sealed class GetSettlementUseCase(
    IPlayRepository playRepo,
    ICharacterStudentRepository charStudentRepo,
    IAttendanceRepository attendanceRepo,
    IPlayFunctionRepository funcRepo,
    IEmployeeRepository employeeRepo,
    IStagePlayStaffRepository staffRepo,
    IOrganizationalUnitRepository unitRepo,
    IAcademicTermRepository termRepo) : IGetSettlementUseCase
{
    public async Task<SettlementData> Execute(string playId)
    {
        var play = await playRepo.GetById(playId)
            ?? throw new NotFoundException($"Play '{playId}' not found");

        var staffList = await staffRepo.GetByEmployeeCode(string.Empty);
        var playStaff = (await staffRepo.GetByEmployeeCode(
            (await employeeRepo.GetByEmail(string.Empty))?.EmployeeCode ?? string.Empty));

        var functions     = await funcRepo.GetByPlayId(playId);
        var studentsChar  = await charStudentRepo.GetStudentsWithCharacterByPlay(playId);
        var termDesc      = await termRepo.GetCurrentTermDescription();

        var startDate = functions.Count > 0 ? functions.Min(f => f.FunctionDate) : DateOnly.FromDateTime(DateTime.Today);
        var endDate   = functions.Count > 0 ? functions.Max(f => f.FunctionDate) : DateOnly.FromDateTime(DateTime.Today);

        var entries = new List<SettlementEntry>();
        foreach (var (student, _) in studentsChar)
        {
            var attended = await attendanceRepo.GetByPlayAndFunction(playId, 0);
            var sessions = attended.Count(a => a.StudentCode == student.StudentCode);
            var hours    = functions
                .Where(f => attended.Any(a => a.StudentCode == student.StudentCode && a.FunctionId == f.FunctionId))
                .Sum(f => f.DurationHours);
            entries.Add(new SettlementEntry(student.StudentCode, student.FullName, student.Email, sessions, hours, termDesc));
        }

        return new SettlementData(
            playId, play.Title,
            string.Empty, string.Empty, string.Empty,
            startDate, endDate, entries);
    }
}
