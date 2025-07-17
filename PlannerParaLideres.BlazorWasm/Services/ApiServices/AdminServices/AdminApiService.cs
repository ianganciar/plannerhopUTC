using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.UserDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.AdminServices;

public class AdminApiService : IAdminApiService
{
    private readonly IBaseApiService _baseApiService;

    public AdminApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<List<UserViewModel>>> GetUsersAsync()
    {
        return await _baseApiService.GetAsync<List<UserViewModel>>("admin/users");
    }

    public async Task<Result> DeleteUserAsync(string userId)
    {
        return await _baseApiService.DeleteAsync($"admin/users/{userId}");
    }

    public async Task<Result> ResetUserPasswordAsync(string userId)
    {
        return await _baseApiService.PostAsync<object?>($"admin/users/{userId}/reset-password", null);
    }

    public async Task<Result> UpdateUserUserAsync(string userId, AdminUpdateUserModel userModel)
    {
        return await _baseApiService.PutAsync($"admin/users/{userId}/update-user", userModel);
    }

    public async Task<Result> RegisterAsync(RegisterUserInputModel model)
    {
        return await _baseApiService.PostAsync("admin/users/register-user", model);
    }
}
