using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Adapters.Out.Persistence.Entities;

[Table("play")]
public sealed class PlayEntity
{
    [Key, Column("play_id")]         public string PlayId { get; set; } = string.Empty;
    [Column("title")]                public string Title { get; set; } = string.Empty;
    [Column("is_active")]            public bool IsActive { get; set; }
    [Column("play_type_id")]         public int? PlayTypeId { get; set; }
    [Column("playwright_id")]        public int? PlaywrightId { get; set; }
    [Column("created_at")]           public DateTimeOffset CreatedAt { get; set; }
    [Column("updated_at")]           public DateTimeOffset UpdatedAt { get; set; }
}

[Table("play_function")]
public sealed class PlayFunctionEntity
{
    [Key, Column("function_id")]     public int FunctionId { get; set; }
    [Column("play_id")]              public string PlayId { get; set; } = string.Empty;
    [Column("theater_id")]           public int? TheaterId { get; set; }
    [Column("modality_id")]          public int? ModalityId { get; set; }
    [Column("function_date")]        public DateOnly FunctionDate { get; set; }
    [Column("start_time")]           public TimeOnly StartTime { get; set; }
    [Column("end_time")]             public TimeOnly EndTime { get; set; }
}

[Table("character_role")]
public sealed class CharacterRoleEntity
{
    [Key, Column("character_id")]    public int CharacterId { get; set; }
    [Column("play_id")]              public string PlayId { get; set; } = string.Empty;
    [Column("character_name")]       public string CharacterName { get; set; } = string.Empty;
}

[Table("character_student")]
public sealed class CharacterStudentEntity
{
    [Column("character_id")]         public int CharacterId { get; set; }
    [Column("student_code")]         public string StudentCode { get; set; } = string.Empty;
    [Column("play_id")]              public string PlayId { get; set; } = string.Empty;
}

[Table("employee")]
public sealed class EmployeeEntity
{
    [Key, Column("employee_code")]           public string EmployeeCode { get; set; } = string.Empty;
    [Column("first_name")]                   public string FirstName { get; set; } = string.Empty;
    [Column("last_name")]                    public string LastName { get; set; } = string.Empty;
    [Column("email")]                        public string Email { get; set; } = string.Empty;
    [Column("identification_number")]        public string IdentificationNumber { get; set; } = string.Empty;
    [Column("password_hash")]                public string PasswordHash { get; set; } = string.Empty;
    [Column("unit_code")]                    public string? UnitCode { get; set; }
    [Column("created_at")]                   public DateTimeOffset CreatedAt { get; set; }
}

[Table("student")]
public sealed class StudentEntity
{
    [Key, Column("student_code")]    public string StudentCode { get; set; } = string.Empty;
    [Column("id_number")]            public string IdNumber { get; set; } = string.Empty;
    [Column("id_type")]              public string IdType { get; set; } = "C.C";
    [Column("first_name")]           public string FirstName { get; set; } = string.Empty;
    [Column("last_name")]            public string LastName { get; set; } = string.Empty;
    [Column("email")]                public string Email { get; set; } = string.Empty;
    [Column("birth_date")]           public DateOnly? BirthDate { get; set; }
    [Column("unit_code")]            public string? UnitCode { get; set; }
    [Column("created_at")]           public DateTimeOffset CreatedAt { get; set; }
}

[Table("student_attendance")]
public sealed class AttendanceEntity
{
    [Key, Column("attendance_id")]   public int AttendanceId { get; set; }
    [Column("student_code")]         public string StudentCode { get; set; } = string.Empty;
    [Column("play_id")]              public string PlayId { get; set; } = string.Empty;
    [Column("function_id")]          public int FunctionId { get; set; }
    [Column("marked_at")]            public DateTimeOffset MarkedAt { get; set; }
}

[Table("stage_play_staff")]
public sealed class StagePlayStaffEntity
{
    [Key, Column("staff_id")]        public int StaffId { get; set; }
    [Column("play_id")]              public string PlayId { get; set; } = string.Empty;
    [Column("employee_code")]        public string EmployeeCode { get; set; } = string.Empty;
    [Column("unit_code")]            public string UnitCode { get; set; } = string.Empty;
    [Column("role_id")]              public string? RoleId { get; set; }
    [Column("term_id")]              public int? TermId { get; set; }
}

[Table("organizational_unit")]
public sealed class OrganizationalUnitEntity
{
    [Key, Column("unit_code")]        public string UnitCode { get; set; } = string.Empty;
    [Column("unit_name")]             public string UnitName { get; set; } = string.Empty;
    [Column("parent_unit_code")]      public string? ParentUnitCode { get; set; }
}

[Table("academic_term")]
public sealed class AcademicTermEntity
{
    [Key, Column("term_id")]          public int TermId { get; set; }
    [Column("term_code")]             public string TermCode { get; set; } = string.Empty;
    [Column("term_description")]      public string TermDescription { get; set; } = string.Empty;
}
