using Domain.Errors;
using Domain.Model;
using Domain.Ports.In;
using Domain.Ports.Out;

namespace Application.UseCases;

public sealed class GetPlayAttendanceUseCase(
    ICharacterStudentRepository charStudentRepo,
    IAttendanceRepository attendanceRepo,
    IPlayFunctionRepository funcRepo,
    IOrganizationalUnitRepository unitRepo) : IGetPlayAttendanceUseCase
{
    public async Task<IReadOnlyList<StudentAttendanceStatus>> Execute(string playId)
    {
        var studentsWithChar = await charStudentRepo.GetStudentsWithCharacterByPlay(playId);
        var currentFunc      = await funcRepo.GetCurrentFunction(playId, DateTime.UtcNow);
        var functionId       = currentFunc?.FunctionId ?? 0;

        var result = new List<StudentAttendanceStatus>();
        foreach (var (student, _) in studentsWithChar)
        {
            var hasAttended = functionId > 0 &&
                              await attendanceRepo.HasAttendance(student.StudentCode, playId, functionId);
            var unit = student.UnitCode is not null
                ? await unitRepo.GetByCode(student.UnitCode)
                : null;
            result.Add(new StudentAttendanceStatus(
                student.StudentCode, student.FullName, student.Email,
                unit?.UnitName ?? string.Empty, hasAttended));
        }
        return result;
    }
}

public sealed class MarkAttendanceUseCase(IAttendanceRepository attendanceRepo) : IMarkAttendanceUseCase
{
    public async Task Execute(MarkAttendanceCommand cmd)
    {
        var already = await attendanceRepo.HasAttendance(cmd.StudentCode, cmd.PlayId, cmd.FunctionId);
        if (already) return;
        await attendanceRepo.MarkAttendance(new Attendance
        {
            StudentCode = cmd.StudentCode,
            PlayId      = cmd.PlayId,
            FunctionId  = cmd.FunctionId,
            MarkedAt    = DateTimeOffset.UtcNow,
        });
    }
}

public sealed class MarkBulkAttendanceUseCase(
    ICharacterStudentRepository charStudentRepo,
    IAttendanceRepository attendanceRepo,
    IPlayFunctionRepository funcRepo) : IMarkBulkAttendanceUseCase
{
    public async Task Execute(BulkAttendanceCommand cmd)
    {
        var studentsWithChar = await charStudentRepo.GetStudentsWithCharacterByPlay(cmd.PlayId);
        foreach (var (student, _) in studentsWithChar)
        {
            var already = await attendanceRepo.HasAttendance(student.StudentCode, cmd.PlayId, cmd.FunctionId);
            if (!already)
                await attendanceRepo.MarkAttendance(new Attendance
                {
                    StudentCode = student.StudentCode,
                    PlayId      = cmd.PlayId,
                    FunctionId  = cmd.FunctionId,
                    MarkedAt    = DateTimeOffset.UtcNow,
                });
        }
    }
}
