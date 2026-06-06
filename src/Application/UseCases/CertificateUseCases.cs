using Domain.Errors;
using Domain.Ports.In;
using Domain.Ports.Out;

namespace Application.UseCases;

public sealed class IssueCertificatesForPlayUseCase(
    ICharacterStudentRepository charStudentRepo,
    ICertificateGenerator certGen,
    IEmailService emailService,
    IAcademicTermRepository termRepo) : IIssueCertificatesForPlayUseCase
{
    public async Task Execute(string playId)
    {
        var studentsChar = await charStudentRepo.GetStudentsWithCharacterByPlay(playId);
        var termDesc     = await termRepo.GetCurrentTermDescription();

        foreach (var (student, characterName) in studentsChar)
        {
            var data = new CertificateData(
                student.FullName, student.StudentCode, playId,
                string.Empty, string.Empty, string.Empty,
                characterName, termDesc, student.Email);
            var pdf = await certGen.GenerateCertificate(data);
            _ = emailService.SendCertificate(data, pdf)
                .ContinueWith(_ => { }, TaskContinuationOptions.OnlyOnFaulted);
        }
    }
}

public sealed class IssueCertificateForStudentUseCase(
    IStudentRepository studentRepo,
    ICharacterStudentRepository charStudentRepo,
    ICertificateGenerator certGen,
    IEmailService emailService,
    IAcademicTermRepository termRepo) : IIssueCertificateForStudentUseCase
{
    public async Task Execute(string playId, string studentCode)
    {
        var student = await studentRepo.GetByCode(studentCode)
            ?? throw new NotFoundException($"Student '{studentCode}' not found");
        var studentsChar = await charStudentRepo.GetStudentsWithCharacterByPlay(playId);
        var (_, characterName) = studentsChar.FirstOrDefault(x => x.Student.StudentCode == studentCode);
        var termDesc = await termRepo.GetCurrentTermDescription();

        var data = new CertificateData(
            student.FullName, student.StudentCode, playId,
            string.Empty, string.Empty, string.Empty,
            characterName ?? string.Empty, termDesc, student.Email);
        var pdf = await certGen.GenerateCertificate(data);
        _ = emailService.SendCertificate(data, pdf)
            .ContinueWith(_ => { }, TaskContinuationOptions.OnlyOnFaulted);
    }
}
