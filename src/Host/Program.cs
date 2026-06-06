using System.Text;
using Adapters.In.Http.Middleware;
using Adapters.Out.Auth;
using Adapters.Out.Email;
using Adapters.Out.Pdf;
using Adapters.Out.Persistence;
using Adapters.Out.Persistence.Repositories;
using Application.UseCases;
using Domain.Ports.In;
using Domain.Ports.Out;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ── Database ───────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<TheaterDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Repositories (Out-ports) ───────────────────────────────────────────────────
builder.Services.AddScoped<IPlayRepository,             PlayRepository>();
builder.Services.AddScoped<IStudentRepository,          StudentRepository>();
builder.Services.AddScoped<IEmployeeRepository,         EmployeeRepository>();
builder.Services.AddScoped<IAttendanceRepository,       AttendanceRepository>();
builder.Services.AddScoped<IPlayFunctionRepository,     PlayFunctionRepository>();
builder.Services.AddScoped<IStagePlayStaffRepository,   StagePlayStaffRepository>();
builder.Services.AddScoped<ICharacterStudentRepository, CharacterStudentRepository>();
builder.Services.AddScoped<IOrganizationalUnitRepository, OrganizationalUnitRepository>();
builder.Services.AddScoped<IAcademicTermRepository,     AcademicTermRepository>();

// ── External service adapters ──────────────────────────────────────────────────
builder.Services.AddScoped<IPasswordVerifier,    BcryptPasswordVerifier>();
builder.Services.AddScoped<IJwtTokenGenerator,   JwtTokenGenerator>();
builder.Services.AddScoped<IEmailService,        SmtpEmailService>();
builder.Services.AddScoped<ICertificateGenerator, QuestPdfCertificateGenerator>();

// ── Use cases (In-ports) ───────────────────────────────────────────────────────
builder.Services.AddScoped<IListPlaysUseCase,               ListPlaysUseCase>();
builder.Services.AddScoped<IGetPlayDetailUseCase,           GetPlayDetailUseCase>();
builder.Services.AddScoped<IGetPlayFunctionsUseCase,        GetPlayFunctionsUseCase>();
builder.Services.AddScoped<IGetTeacherPlaysUseCase,         GetTeacherPlaysUseCase>();
builder.Services.AddScoped<IListStudentsUseCase,            ListStudentsUseCase>();
builder.Services.AddScoped<IRegisterStudentUseCase,         RegisterStudentUseCase>();
builder.Services.AddScoped<IAuthenticateEmployeeUseCase,    AuthenticateEmployeeUseCase>();
builder.Services.AddScoped<IGetPlayAttendanceUseCase,       GetPlayAttendanceUseCase>();
builder.Services.AddScoped<IMarkAttendanceUseCase,          MarkAttendanceUseCase>();
builder.Services.AddScoped<IMarkBulkAttendanceUseCase,      MarkBulkAttendanceUseCase>();
builder.Services.AddScoped<IGetSettlementUseCase,           GetSettlementUseCase>();
builder.Services.AddScoped<IIssueCertificatesForPlayUseCase,  IssueCertificatesForPlayUseCase>();
builder.Services.AddScoped<IIssueCertificateForStudentUseCase, IssueCertificateForStudentUseCase>();

// ── Authentication ─────────────────────────────────────────────────────────────
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Jwt:Secret must be configured");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer           = false,
            ValidateAudience         = false,
            ClockSkew                = TimeSpan.Zero,
        };
    });
builder.Services.AddAuthorization();

// ── CORS ───────────────────────────────────────────────────────────────────────
builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// ── Controllers ────────────────────────────────────────────────────────────────
builder.Services.AddControllers();

var app = builder.Build();

// ── Migrate on startup ─────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TheaterDbContext>();
    db.Database.Migrate();
}

// ── Pipeline ───────────────────────────────────────────────────────────────────
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "theater-management" }));

app.Run();
