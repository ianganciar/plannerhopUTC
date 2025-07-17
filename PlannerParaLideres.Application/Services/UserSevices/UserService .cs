using FluentValidation;
using Microsoft.AspNetCore.Identity;
using PlannerParaLideres.Application.Services.EmailServices;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Infrastructure.Auth;
using PlannerParaLideres.Shared.DTOs.UserDtos;
using PlannerParaLideres.Shared.ResultPattern;
using System.Net;

namespace PlannerParaLideres.Application.Services.UserSevices;
public class UserService : IUserService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IValidator<UpdateUserProfileNames> _validatorNames;
    private readonly IValidator<UpdateUserProfilePasswordInputModel> _validatorPassword;
    private readonly IEmailService _emailService;

    public UserService(UserManager<AppUser> userManager, IJwtTokenGenerator jwtTokenGenerator, IValidator<UpdateUserProfileNames> validatorNames, IValidator<UpdateUserProfilePasswordInputModel> validatorPassword, IEmailService emailService)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _validatorNames = validatorNames;
        _validatorPassword = validatorPassword;
        _emailService = emailService;
    }

    public async Task<Result<AuthUserViewModel>> LoginUserAsync(LoginUserInputModel model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            return Result.Failure<AuthUserViewModel>(
                "Invalid email or password", HttpStatusCode.BadRequest);
        }

        // Verifica se o usuário está bloqueado
        if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow)
        {
            return Result.Failure<AuthUserViewModel>(
                "A conta está bloqueada. Entre em contato com o suporte.", HttpStatusCode.Forbidden);
        }

        var passwordValid = await _userManager.CheckPasswordAsync(user, model.Password);
        if (!passwordValid)
        {
            return Result.Failure<AuthUserViewModel>(
                "Invalid email or password", HttpStatusCode.BadRequest);
        }

        user.LastLoginDate = DateTime.UtcNow;

        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtTokenGenerator.GenerateToken(user, roles);

        var response = new AuthUserViewModel { Token = token };
        return Result.Success(response);
    }

    public async Task<Result> UpdateUserProfileNamesAsync(string email, UpdateUserProfileNames model)
    {
        var validationResult = await _validatorNames.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result.Failure("Dados inválidos", HttpStatusCode.BadRequest, errors);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure("Usuário não encontrado", HttpStatusCode.NotFound);

        // Atualiza nome e sobrenome
        user.FirstName = model.FirstName;
        user.LastName = model.LastName;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
            return Result.Failure("Erro ao atualizar perfil", HttpStatusCode.BadRequest, updateResult.Errors.Select(e => e.Description).ToList());

        return Result.Success("Perfil atualizado com sucesso");
    }

    public async Task<Result> UpdateUserProfilePasswordAsync(string email, UpdateUserProfilePasswordInputModel model)
    {
        var validationResult = await _validatorPassword.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result.Failure("Dados inválidos", HttpStatusCode.BadRequest, errors);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure("Usuário não encontrado", HttpStatusCode.NotFound);

        var passwordCheck = await _userManager.CheckPasswordAsync(user, model.CurrentPassword);
        if (!passwordCheck)
        {
            return Result.Failure("Senha atual incorreta", HttpStatusCode.BadRequest);
        }

        var changeResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!changeResult.Succeeded)
        {            
            return Result.Failure("Erro ao alterar a senha", HttpStatusCode.BadRequest);
        }

        return Result.Success();
    }    

    public async Task<Result<UpdateUserProfileInputModel>> GetUserProfileAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure<UpdateUserProfileInputModel>("Usuário não encontrado", HttpStatusCode.NotFound);

        var profile = new UpdateUserProfileInputModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? string.Empty,
        };

        return Result.Success(profile);
    }

    public async Task<Result> ForgotPasswordAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure("Usuário não encontrado", HttpStatusCode.NotFound);

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var encodedToken = Uri.EscapeDataString(token);
        var resetUrl = $"https://zealous-dune-0b07d830f.4.azurestaticapps.net/reset-password?email={Uri.EscapeDataString(email)}&token={encodedToken}";

        var message = $"Olá {user.FirstName},\n\n" +
                      $"Você solicitou a redefinição de senha. Clique no link abaixo para criar uma nova senha:\n\n" +
                      $"{resetUrl}\n\n" +
                      $"Se você não solicitou isso, apenas ignore este e-mail.\n\n" +
                      $"Equipe Protagonize";

        await _emailService.SendAsync(user.Email!, "Redefinição de Senha", message);

        return Result.Success("E-mail de redefinição enviado.");
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordInputModel model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
            return Result.Failure("Usuário não encontrado", HttpStatusCode.NotFound);

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

        if (!result.Succeeded)
        {
            return Result.Failure("Erro ao redefinir a senha", HttpStatusCode.BadRequest, result.Errors.Select(e => e.Description).ToList());
        }

        return Result.Success("Senha redefinida com sucesso.");
    }


}

