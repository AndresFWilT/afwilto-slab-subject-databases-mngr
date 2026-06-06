using Adapters.Out.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Adapters.Out.Persistence;

public sealed class TheaterDbContext(DbContextOptions<TheaterDbContext> options) : DbContext(options)
{
    public DbSet<PlayEntity>              Plays              => Set<PlayEntity>();
    public DbSet<PlayFunctionEntity>      PlayFunctions      => Set<PlayFunctionEntity>();
    public DbSet<CharacterRoleEntity>     CharacterRoles     => Set<CharacterRoleEntity>();
    public DbSet<CharacterStudentEntity>  CharacterStudents  => Set<CharacterStudentEntity>();
    public DbSet<EmployeeEntity>          Employees          => Set<EmployeeEntity>();
    public DbSet<StudentEntity>           Students           => Set<StudentEntity>();
    public DbSet<AttendanceEntity>        Attendances        => Set<AttendanceEntity>();
    public DbSet<StagePlayStaffEntity>    StagePlayStaff     => Set<StagePlayStaffEntity>();
    public DbSet<OrganizationalUnitEntity> OrganizationalUnits => Set<OrganizationalUnitEntity>();
    public DbSet<AcademicTermEntity>      AcademicTerms      => Set<AcademicTermEntity>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<CharacterStudentEntity>()
            .HasKey(e => new { e.CharacterId, e.StudentCode, e.PlayId });

        mb.Entity<AttendanceEntity>()
            .HasIndex(e => new { e.StudentCode, e.PlayId, e.FunctionId })
            .IsUnique();
    }
}
