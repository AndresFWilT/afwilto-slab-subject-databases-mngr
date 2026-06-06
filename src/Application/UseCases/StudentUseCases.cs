using Domain.Errors;
using Domain.Model;
using Domain.Ports.In;
using Domain.Ports.Out;

namespace Application.UseCases;

public sealed class ListStudentsUseCase(IStudentRepository studentRepo) : IListStudentsUseCase
{
    public Task<IReadOnlyList<Student>> Execute() => studentRepo.GetAll();
}

public sealed class RegisterStudentUseCase(
    IStudentRepository studentRepo,
    IPlayFunctionRepository funcRepo,
    IEmailService emailService) : IRegisterStudentUseCase
{
    public async Task Execute(RegisterStudentCommand cmd)
    {
        if (await studentRepo.ExistsByCode(cmd.StudentCode))
            throw new DuplicateException($"Student code '{cmd.StudentCode}' is already registered");

        var student = new Student
        {
            StudentCode = cmd.StudentCode,
            IdNumber    = cmd.IdNumber,
            IdType      = cmd.IdType,
            FirstName   = cmd.FirstName,
            LastName    = cmd.LastName,
            Email       = cmd.Email,
            BirthDate   = cmd.BirthDate,
            UnitCode    = cmd.UnitCode,
            CreatedAt   = DateTimeOffset.UtcNow,
        };

        await studentRepo.Add(student);

        var scheduledAt = DateTime.UtcNow.AddDays(1).Date.AddHours(10);
        _ = emailService.SendAuditionScheduled(student, scheduledAt)
            .ContinueWith(t => { /* swallow email errors */ }, TaskContinuationOptions.OnlyOnFaulted);
    }
}
