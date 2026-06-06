using Domain.Errors;
using Domain.Model;
using Domain.Ports.In;
using Domain.Ports.Out;

namespace Application.UseCases;

public sealed class ListPlaysUseCase(IPlayRepository playRepo) : IListPlaysUseCase
{
    public Task<IReadOnlyList<Play>> Execute() => playRepo.GetAll();
}

public sealed class GetPlayDetailUseCase(IPlayRepository playRepo) : IGetPlayDetailUseCase
{
    public async Task<Play> Execute(string playId)
    {
        var play = await playRepo.GetById(playId);
        return play ?? throw new NotFoundException($"Play '{playId}' not found");
    }
}

public sealed class GetPlayFunctionsUseCase(IPlayFunctionRepository funcRepo) : IGetPlayFunctionsUseCase
{
    public Task<IReadOnlyList<PlayFunction>> Execute(string playId) =>
        funcRepo.GetByPlayId(playId);
}

public sealed class GetTeacherPlaysUseCase(IPlayRepository playRepo) : IGetTeacherPlaysUseCase
{
    public Task<IReadOnlyList<Play>> Execute(string employeeCode) =>
        playRepo.GetByEmployeeCode(employeeCode);
}
