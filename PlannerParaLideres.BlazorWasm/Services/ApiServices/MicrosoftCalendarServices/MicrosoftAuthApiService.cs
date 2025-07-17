using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.MicrosoftCalendarDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.MicrosoftCalendarServices;

public class MicrosoftAuthApiService : IMicrosoftAuthApiService
{
    private readonly IBaseApiService _baseApiService;

    public MicrosoftAuthApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<MicrosoftAuthUrlDto>> GetMicrosoftAuthUrlAsync()
    {
        return await _baseApiService.GetAsync<MicrosoftAuthUrlDto>("microsoft-auth/connect");
    }

    public async Task<Result<MicrosoftConnectionStatusDto>> GetConnectionStatusAsync()
    {
        return await _baseApiService.GetAsync<MicrosoftConnectionStatusDto>("microsoft-auth/status");
    }

    public async Task<Result> DisconnectMicrosoftAccountAsync()
    {
        return await _baseApiService.DeleteAsync("microsoft-auth/disconnect");
    }
}