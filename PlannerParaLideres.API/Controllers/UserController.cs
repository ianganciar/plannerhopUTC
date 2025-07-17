using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Application.Services.UserSevices;
using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using PlannerParaLideres.Shared.DTOs.UserDtos;
using System.Security.Claims;

namespace PlannerParaLideres.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserInputModel model)
    {
        var result = await _userService.LoginUserAsync(model);

        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error, Details = result.ErrorDetails });
    }

    [Authorize]
    [HttpPut("update-profile-names")]
    public async Task<IActionResult> UpdateProfileNames([FromBody] UpdateUserProfileNames model)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _userService.UpdateUserProfileNamesAsync(userEmail, model);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error, Details = result.ErrorDetails });
    }

    [Authorize]
    [HttpPut("update-profile-password")]
    public async Task<IActionResult> UpdateProfilePassword([FromBody] UpdateUserProfilePasswordInputModel model)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _userService.UpdateUserProfilePasswordAsync(userEmail, model);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error, Details = result.ErrorDetails });
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> GetUserProfile()
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _userService.GetUserProfileAsync(userEmail);

        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error, Details = result.ErrorDetails });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] string email)
    {
        var result = await _userService.ForgotPasswordAsync(email);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error, Details = result.ErrorDetails });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordInputModel model)
    {
        var result = await _userService.ResetPasswordAsync(model);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error, Details = result.ErrorDetails });
    }

}
