using PlannerParaLideres.Shared.DTOs.UserDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.UserSevices;
public interface IUserService
{
    Task<Result<AuthUserViewModel>> LoginUserAsync(LoginUserInputModel model);
    Task<Result> UpdateUserProfileNamesAsync(string email, UpdateUserProfileNames model);
    Task<Result> UpdateUserProfilePasswordAsync(string email, UpdateUserProfilePasswordInputModel model);
    Task<Result<UpdateUserProfileInputModel>> GetUserProfileAsync(string email); 
    Task<Result> ForgotPasswordAsync(string email);
    Task<Result> ResetPasswordAsync(ResetPasswordInputModel model);
}