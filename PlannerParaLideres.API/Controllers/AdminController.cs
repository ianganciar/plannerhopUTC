using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Application.Services.AdminServices;
using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using PlannerParaLideres.Shared.DTOs.UserDtos;

namespace PlannerParaLideres.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/users")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var result = await _adminService.GetAllUsersAsync();
        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto
            {
                Message = result.Error,
                Details = result.ErrorDetails
            });
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> DeleteUser(string userId)
    {
        var result = await _adminService.DeleteUserAsync(userId);
        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto
            {
                Message = result.Error,
                Details = result.ErrorDetails
            });
    }

    [HttpPost("{userId}/reset-password")]
    public async Task<IActionResult> ResetPassword(string userId)
    {
        var result = await _adminService.ResetUserPasswordAsync(userId);
        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto
            {
                Message = result.Error,
                Details = result.ErrorDetails
            });
    }

    [HttpPut("{userId}/update-user")]
    public async Task<IActionResult> UpdateUserRole(string userId, [FromBody] AdminUpdateUserModel userModel)
    {
        var result = await _adminService.UpdateUserAsync(userId, userModel);
        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto
            {
                Message = result.Error,
                Details = result.ErrorDetails
            });
    }

    [HttpPost("register-user")]
    public async Task<IActionResult> Register([FromBody] RegisterUserInputModel model)
    {
        var result = await _adminService.RegisterUserAsync(model);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto
            {
                Message = "Usuário registrado, mas houve um erro ao gerar o token.",
                Details = result.ErrorDetails
                
            });
    }
}
