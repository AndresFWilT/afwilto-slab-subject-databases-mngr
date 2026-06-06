using Adapters.Out.Persistence.Entities;
using Domain.Model;
using Domain.Ports.Out;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Out.Persistence.Repositories;

public sealed class PlayRepository(TheaterDbContext db) : IPlayRepository
{
    public async Task<IReadOnlyList<Play>> GetAll() =>
        (await db.Plays.AsNoTracking().ToListAsync()).Select(Map).ToList();

    public async Task<Play?> GetById(string playId) =>
        (await db.Plays.AsNoTracking().FirstOrDefaultAsync(p => p.PlayId == playId)) is { } e ? Map(e) : null;

    public async Task<IReadOnlyList<Play>> GetByEmployeeCode(string employeeCode)
    {
        var playIds = await db.StagePlayStaff
            .AsNoTracking()
            .Where(s => s.EmployeeCode == employeeCode)
            .Select(s => s.PlayId)
            .ToListAsync();
        return (await db.Plays.AsNoTracking().Where(p => playIds.Contains(p.PlayId)).ToListAsync())
            .Select(Map).ToList();
    }

    public async Task Update(Play play)
    {
        var entity = await db.Plays.FindAsync(play.PlayId);
        if (entity is null) return;
        entity.Title     = play.Title;
        entity.IsActive  = play.IsActive;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();
    }

    private static Play Map(PlayEntity e) => new()
    {
        PlayId = e.PlayId, Title = e.Title, IsActive = e.IsActive,
        PlayTypeId = e.PlayTypeId, PlaywrightId = e.PlaywrightId,
        CreatedAt = e.CreatedAt, UpdatedAt = e.UpdatedAt,
    };
}

public sealed class StudentRepository(TheaterDbContext db) : IStudentRepository
{
    public async Task<IReadOnlyList<Student>> GetAll() =>
        (await db.Students.AsNoTracking().ToListAsync()).Select(Map).ToList();

    public async Task<Student?> GetByCode(string code) =>
        (await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.StudentCode == code)) is { } e ? Map(e) : null;

    public async Task Add(Student student)
    {
        db.Students.Add(new StudentEntity
        {
            StudentCode = student.StudentCode, IdNumber = student.IdNumber,
            IdType = student.IdType, FirstName = student.FirstName,
            LastName = student.LastName, Email = student.Email,
            BirthDate = student.BirthDate, UnitCode = student.UnitCode,
            CreatedAt = student.CreatedAt,
        });
        await db.SaveChangesAsync();
    }

    public Task<bool> ExistsByCode(string code) =>
        db.Students.AnyAsync(s => s.StudentCode == code);

    private static Student Map(StudentEntity e) => new()
    {
        StudentCode = e.StudentCode, IdNumber = e.IdNumber, IdType = e.IdType,
        FirstName = e.FirstName, LastName = e.LastName, Email = e.Email,
        BirthDate = e.BirthDate, UnitCode = e.UnitCode, CreatedAt = e.CreatedAt,
    };
}

public sealed class EmployeeRepository(TheaterDbContext db) : IEmployeeRepository
{
    public async Task<Employee?> GetByEmail(string email) =>
        (await db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Email == email)) is { } en ? Map(en) : null;

    public async Task<Employee?> GetByCode(string code) =>
        (await db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.EmployeeCode == code)) is { } en ? Map(en) : null;

    private static Employee Map(EmployeeEntity e) => new()
    {
        EmployeeCode = e.EmployeeCode, FirstName = e.FirstName, LastName = e.LastName,
        Email = e.Email, IdentificationNumber = e.IdentificationNumber,
        PasswordHash = e.PasswordHash, UnitCode = e.UnitCode, CreatedAt = e.CreatedAt,
    };
}

public sealed class AttendanceRepository(TheaterDbContext db) : IAttendanceRepository
{
    public async Task<IReadOnlyList<Attendance>> GetByPlayAndFunction(string playId, int functionId) =>
        (await db.Attendances.AsNoTracking()
            .Where(a => a.PlayId == playId && (functionId == 0 || a.FunctionId == functionId))
            .ToListAsync())
        .Select(a => new Attendance
        {
            AttendanceId = a.AttendanceId, StudentCode = a.StudentCode,
            PlayId = a.PlayId, FunctionId = a.FunctionId, MarkedAt = a.MarkedAt,
        }).ToList();

    public Task<bool> HasAttendance(string studentCode, string playId, int functionId) =>
        db.Attendances.AnyAsync(a =>
            a.StudentCode == studentCode && a.PlayId == playId && a.FunctionId == functionId);

    public async Task MarkAttendance(Attendance attendance)
    {
        db.Attendances.Add(new AttendanceEntity
        {
            StudentCode = attendance.StudentCode, PlayId = attendance.PlayId,
            FunctionId = attendance.FunctionId, MarkedAt = attendance.MarkedAt,
        });
        await db.SaveChangesAsync();
    }
}

public sealed class PlayFunctionRepository(TheaterDbContext db) : IPlayFunctionRepository
{
    public async Task<IReadOnlyList<PlayFunction>> GetByPlayId(string playId) =>
        (await db.PlayFunctions.AsNoTracking().Where(f => f.PlayId == playId).ToListAsync())
        .Select(Map).ToList();

    public async Task<PlayFunction?> GetCurrentFunction(string playId, DateTime now)
    {
        var today = DateOnly.FromDateTime(now);
        var time  = TimeOnly.FromDateTime(now);
        var entity = await db.PlayFunctions.AsNoTracking()
            .Where(f => f.PlayId == playId && f.FunctionDate == today &&
                        f.StartTime <= time && f.EndTime >= time)
            .FirstOrDefaultAsync();
        return entity is null ? null : Map(entity);
    }

    private static PlayFunction Map(PlayFunctionEntity e) => new()
    {
        FunctionId = e.FunctionId, PlayId = e.PlayId, TheaterId = e.TheaterId,
        ModalityId = e.ModalityId, FunctionDate = e.FunctionDate,
        StartTime = e.StartTime, EndTime = e.EndTime,
    };
}

public sealed class StagePlayStaffRepository(TheaterDbContext db) : IStagePlayStaffRepository
{
    public async Task<IReadOnlyList<StagePlayStaff>> GetByEmployeeCode(string employeeCode) =>
        (await db.StagePlayStaff.AsNoTracking()
            .Where(s => s.EmployeeCode == employeeCode || string.IsNullOrEmpty(employeeCode))
            .ToListAsync())
        .Select(s => new StagePlayStaff
        {
            StaffId = s.StaffId, PlayId = s.PlayId, EmployeeCode = s.EmployeeCode,
            UnitCode = s.UnitCode, RoleId = s.RoleId, TermId = s.TermId,
        }).ToList();
}

public sealed class CharacterStudentRepository(TheaterDbContext db) : ICharacterStudentRepository
{
    public async Task<IReadOnlyList<(Student Student, string CharacterName)>> GetStudentsWithCharacterByPlay(string playId)
    {
        var query = from cs in db.CharacterStudents
                    join s  in db.Students       on cs.StudentCode  equals s.StudentCode
                    join cr in db.CharacterRoles  on new { cs.CharacterId, cs.PlayId }
                                                  equals new { cr.CharacterId, cr.PlayId }
                    where cs.PlayId == playId
                    select new { s, cr.CharacterName };

        return (await query.AsNoTracking().ToListAsync())
            .Select(x => (new Student
            {
                StudentCode = x.s.StudentCode, IdNumber = x.s.IdNumber, IdType = x.s.IdType,
                FirstName = x.s.FirstName, LastName = x.s.LastName, Email = x.s.Email,
                BirthDate = x.s.BirthDate, UnitCode = x.s.UnitCode, CreatedAt = x.s.CreatedAt,
            }, x.CharacterName)).ToList();
    }
}

public sealed class OrganizationalUnitRepository(TheaterDbContext db) : IOrganizationalUnitRepository
{
    public async Task<OrganizationalUnit?> GetByCode(string code) =>
        (await db.OrganizationalUnits.AsNoTracking().FirstOrDefaultAsync(u => u.UnitCode == code)) is { } e
            ? new OrganizationalUnit { UnitCode = e.UnitCode, UnitName = e.UnitName, ParentUnitCode = e.ParentUnitCode }
            : null;

    public async Task<OrganizationalUnit?> GetParentOf(string code)
    {
        var unit = await db.OrganizationalUnits.AsNoTracking().FirstOrDefaultAsync(u => u.UnitCode == code);
        if (unit?.ParentUnitCode is null) return null;
        return await GetByCode(unit.ParentUnitCode);
    }
}

public sealed class AcademicTermRepository(TheaterDbContext db) : IAcademicTermRepository
{
    public async Task<string> GetCurrentTermDescription() =>
        (await db.AcademicTerms.AsNoTracking().OrderByDescending(t => t.TermId).FirstOrDefaultAsync())
            ?.TermDescription ?? "Current Term";
}
