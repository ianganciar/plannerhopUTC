using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.Shared.DTOs.UserDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.UserServices;

public class UserApiService : IUserApiService
{
    private readonly IBaseApiService _baseApiService;

    public UserApiService(IBaseApiService baseApiService)
    {
        _baseApiService = baseApiService;
    }

    public async Task<Result<AuthUserViewModel>> LoginAsync(LoginUserInputModel model)
    {
        return await _baseApiService.PostWithResponseAsync<LoginUserInputModel, AuthUserViewModel>("user/login", model);
    }
    public async Task<Result> UpdateProfileNamesAsync(UpdateUserProfileNames model)
    {
        return await _baseApiService.PutAsync("user/update-profile-names", model);
    }

    public async Task<Result> UpdateProfilePasswordAsync(UpdateUserProfilePasswordInputModel model)
    {
        return await _baseApiService.PutAsync("user/update-profile-password", model);
    }   
    public async Task<Result<UpdateUserProfileInputModel>> GetUserProfileAsync()
    {
        return await _baseApiService.GetAsync<UpdateUserProfileInputModel>("user/profile");
    }

    public async Task<Result> ForgotPasswordAsync(string email)
    {
        return await _baseApiService.PostAsync("user/forgot-password", email);
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordInputModel model)
    {
        return await _baseApiService.PostAsync("user/reset-password", model);
    }


}
