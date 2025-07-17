using Microsoft.AspNetCore.Identity;
using PlannerParaLideres.Application.Services.AdminServices;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.UserDtos;
using PlannerParaLideres.Shared.DTOs.WebhookDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.GuruWebhookServices;
public class GuruWebhookService : IGuruWebhookService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IAdminService _adminService;

    public GuruWebhookService(UserManager<AppUser> userManager, IAdminService adminService)
    {
        _userManager = userManager;
        _adminService = adminService;
    }

    public async Task<Result> ProcessSubscriptionAsync(GuruSubscriptionWebhookDto dto)
    {
        var email = dto.Subscriber.Email.Trim().ToLowerInvariant();
        var name = dto.Subscriber.Name?.Trim();
        var existingUser = await _userManager.FindByEmailAsync(email);

        if (dto.LastStatus.ToLowerInvariant() == "active")
        {
            if (existingUser == null)
            {
                var nameParts = (name ?? "").Split(' ', 2);
                var input = new RegisterUserInputModel
                {
                    Email = email,
                    FirstName = nameParts.ElementAtOrDefault(0) ?? "Usuário",
                    LastName = nameParts.ElementAtOrDefault(1) ?? "",
                    IsAdmin = false
                };

                return await _adminService.RegisterUserAsync(input);
            }

            else
            {
                // Ativa o usuário (remove bloqueio)
                if (existingUser.LockoutEnd != null)
                {
                    existingUser.LockoutEnd = null;
                    await _userManager.UpdateAsync(existingUser);
                }

                return Result.Success();
            }
        }
        else if (dto.LastStatus.ToLowerInvariant() is "cancelled" or "expired")
        {
            if (existingUser != null)
            {
                existingUser.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
                await _userManager.UpdateAsync(existingUser);
            }

            return Result.Success();
        }

        return Result.Failure("Status inválido ou não suportado.");
    }
}
