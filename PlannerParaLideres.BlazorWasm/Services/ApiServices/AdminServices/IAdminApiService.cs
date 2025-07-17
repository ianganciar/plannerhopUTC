using PlannerParaLideres.Shared.DTOs.UserDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.AdminServices;

public interface IAdminApiService
{
    Task<Result<List<UserViewModel>>> GetUsersAsync();
    Task<Result> DeleteUserAsync(string userId);
    Task<Result> ResetUserPasswordAsync(string userId);
    Task<Result> UpdateUserUserAsync(string userId, AdminUpdateUserModel userModel);
    Task<Result> RegisterAsync(RegisterUserInputModel model);
}
