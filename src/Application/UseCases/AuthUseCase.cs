using Domain.Errors;
using Domain.Ports.In;
using Domain.Ports.Out;

namespace Application.UseCases;

public sealed class AuthenticateEmployeeUseCase(
    IEmployeeRepository employeeRepo,
    IJwtTokenGenerator jwtGenerator,
    IPasswordVerifier passwordVerifier) : IAuthenticateEmployeeUseCase
{
    public async Task<AuthResult> Execute(string email, string password)
    {
        var employee = await employeeRepo.GetByEmail(email)
            ?? throw new NotFoundException($"Employee with email '{email}' not found");

        if (!passwordVerifier.Verify(password, employee.PasswordHash))
            throw new UnauthorizedException("Invalid credentials");

        var token = jwtGenerator.Generate(employee.EmployeeCode, employee.Email);
        return new AuthResult(token, employee.EmployeeCode, employee.FullName, employee.Email);
    }
}
