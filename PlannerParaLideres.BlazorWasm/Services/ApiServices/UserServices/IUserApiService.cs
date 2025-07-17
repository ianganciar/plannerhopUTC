using PlannerParaLideres.Shared.DTOs.UserDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.UserServices;

public interface IUserApiService
{
    Task<Result<AuthUserViewModel>> LoginAsync(LoginUserInputModel model);
    Task<Result> UpdateProfileNamesAsync(UpdateUserProfileNames model);
    Task<Result> UpdateProfilePasswordAsync(UpdateUserProfilePasswordInputModel model);
    Task<Result<UpdateUserProfileInputModel>> GetUserProfileAsync();
    Task<Result> ForgotPasswordAsync(string email);
    Task<Result> ResetPasswordAsync(ResetPasswordInputModel model);

}
