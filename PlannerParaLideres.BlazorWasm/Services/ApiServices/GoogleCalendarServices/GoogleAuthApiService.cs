using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.GoogleCalendarDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.GoogleCalendarServices;

public class GoogleAuthApiService : IGoogleAuthApiService
{
    private readonly IBaseApiService _baseApiService;

    public GoogleAuthApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<GoogleAuthUrlDto>> GetGoogleAuthUrlAsync()
    {
        return await _baseApiService.GetAsync<GoogleAuthUrlDto>("google-auth/connect");
    }

    public async Task<Result<GoogleConnectionStatusDto>> GetConnectionStatusAsync()
    {
        return await _baseApiService.GetAsync<GoogleConnectionStatusDto>("google-auth/status");
    }

    public async Task<Result> DisconnectGoogleAccountAsync()
    {
        return await _baseApiService.DeleteAsync("google-auth/disconnect");
    }
}
