using PlannerParaLideres.Shared.DTOs.UserDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.AdminServices;
public interface IAdminService
{
    Task<Result<List<UserViewModel>>> GetAllUsersAsync();
    Task<Result> DeleteUserAsync(string userId);
    Task<Result> ResetUserPasswordAsync(string userId);
    Task<Result> UpdateUserAsync(string userId, AdminUpdateUserModel userModel);
    Task<Result> RegisterUserAsync(RegisterUserInputModel model);
}