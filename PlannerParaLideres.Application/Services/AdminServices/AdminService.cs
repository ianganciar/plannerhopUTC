using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PlannerParaLideres.Application.Services.EmailServices;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Infrastructure.Auth;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.UserDtos;
using PlannerParaLideres.Shared.ResultPattern;
using System.Net;
using System.Security.Cryptography;

namespace PlannerParaLideres.Application.Services.AdminServices
{
    public class AdminService : IAdminService
    {

        private readonly IValidator<RegisterUserInputModel> _createUserValidator;

        private readonly IUnitOfWork _unitOfWork;

        private readonly UserManager<AppUser> _userManager;

        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IEmailService _emailService;

        public AdminService(IValidator<RegisterUserInputModel> createUserValidator, IUnitOfWork unitOfWork, UserManager<AppUser> userManager, IJwtTokenGenerator jwtTokenGenerator, IEmailService emailService)
        {
            _createUserValidator = createUserValidator;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _jwtTokenGenerator = jwtTokenGenerator;
            _emailService = emailService;
        }

        public async Task<Result<List<UserViewModel>>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var userViewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                userViewModels.Add(new UserViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? string.Empty,
                    IsActive = user.LockoutEnd == null,
                    CreatedAt = user.CreatedAt,
                    LastLogin = user.LastLoginDate
                });
            }

            return Result.Success(userViewModels);
        }


        public async Task<Result> UpdateUserAsync(string userId, AdminUpdateUserModel userModel)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result.Failure("Usuário não encontrado", HttpStatusCode.NotFound);

            // Obtém os papéis do usuário
            var currentRoles = await _userManager.GetRolesAsync(user);

            // Verifica se o usuário é Admin e se está tentando ser inativado
            if (currentRoles.Contains("Admin") && !userModel.IsActive)
            {
                return Result.Failure("Não é possível inativar um administrador.", HttpStatusCode.BadRequest);
            }

            // Atualiza informações básicas
            user.FirstName = userModel.FirstName;
            user.LastName = userModel.LastName;
            user.Email = userModel.Email;
            user.UserName = userModel.Email;

            // Atualiza Status (Ativo/Inativo)
            if (!user.LockoutEnabled)
            {
                user.LockoutEnabled = true;
            }
            user.LockoutEnd = userModel.IsActive ? null : DateTimeOffset.UtcNow.AddYears(100);

            // Atualiza Roles do usuário
            var newRole = new List<string> { userModel.Role };
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRolesAsync(user, newRole);

            // Atualiza o usuário no banco
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                return Result.Failure("Erro ao atualizar usuário", HttpStatusCode.BadRequest, updateResult.Errors.Select(e => e.Description).ToList());
            }

            return Result.Success();
        }

        public async Task<Result> DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result.Failure("Usuário não encontrado", HttpStatusCode.NotFound);

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
                return Result.Failure("Não é possível excluir um administrador.", HttpStatusCode.BadRequest);

            var deleteResult = await _userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
                return Result.Failure("Erro ao excluir usuário.", HttpStatusCode.BadRequest, deleteResult.Errors.Select(e => e.Description).ToList());

            return Result.Success();
        }

        public async Task<Result> ResetUserPasswordAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result.Failure("Usuário não encontrado", HttpStatusCode.NotFound);

            // Gerar nova senha aleatória
            var novaSenha = GenerateRandomPassword();

            // Gerar token e redefinir senha
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, token, novaSenha);

            if (!resetResult.Succeeded)
                return Result.Failure("Erro ao redefinir senha");

            // Enviar email com a nova senha
            await _emailService.SendAsync(
                user.Email!,
                "Sua senha foi redefinida - Planner para Líderes Protagonize",
                $"Olá {user.FirstName},\n\n" +
                $"Sua senha foi redefinida com sucesso!\n\n" +
                $"Nova senha: {novaSenha}\n\n" +
                $"Acesse o sistema e altere sua senha assim que possível.\n\n" +
                $"Abraços,\nEquipe Protagonize"
            );

            return Result.Success();
        }

        public async Task<Result> RegisterUserAsync(RegisterUserInputModel model)
        {
            var validationResult = await _createUserValidator.ValidateAsync(model);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Result.Failure(
                    "Erro de validação",
                    HttpStatusCode.BadRequest,
                    errors);
            }

            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                return Result.Failure("E-mail já cadastrado", HttpStatusCode.Conflict);
            }

            var user = new AppUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.Email,
                Email = model.Email,
                CreatedAt = DateTime.UtcNow
            };

            var password = GenerateRandomPassword();

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => e.Description)
                    .ToList();

                return Result.Failure(
                    "Erro ao criar usuário",
                    HttpStatusCode.BadRequest,
                    errors);
            }

            var role = model.IsAdmin ? "Admin" : "User";

            await _userManager.AddToRoleAsync(user, role);
            await _unitOfWork.SaveChangesAsync();

            await _emailService.SendAsync(
    user.Email!,
    "Bem-vindo ao Planner para Líderes Protagonize",
    $"Olá {user.FirstName},\n\n" +
    $"Sua conta foi criada com sucesso! Aqui estão os dados de acesso:\n\n" +
    $"Email: {user.Email}\n" +
    $"Senha: {password}\n\n" +
    $"Altere sua senha após fazer login no sistema.\n\n" +
    $"Abraços,\nEquipe Protagonize"
);

            return Result.Success();
        }

        private string GenerateRandomPassword(int length = 10)
        {
            const string uppercase = "ABCDEFGHJKLMNOPQRSTUVWXYZ";
            const string lowercase = "abcdefghijkmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string special = "@!$%&*";
            const string all = uppercase + lowercase + digits + special;

            var res = new char[length];
            var rng = RandomNumberGenerator.Create();

            // Garantir pelo menos 1 de cada tipo
            res[0] = uppercase[GetRandomIndex(rng, uppercase.Length)];
            res[1] = lowercase[GetRandomIndex(rng, lowercase.Length)];
            res[2] = digits[GetRandomIndex(rng, digits.Length)];
            res[3] = special[GetRandomIndex(rng, special.Length)];

            for (int i = 4; i < length; i++)
            {
                res[i] = all[GetRandomIndex(rng, all.Length)];
            }

            // Embaralhar a senha para evitar padrão fixo
            return new string(res.OrderBy(x => Guid.NewGuid()).ToArray());
        }

        private int GetRandomIndex(RandomNumberGenerator rng, int max)
        {
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            return (int)(BitConverter.ToUInt32(bytes, 0) % (uint)max);
        }




    }
}
