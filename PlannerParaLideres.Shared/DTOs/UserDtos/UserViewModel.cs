namespace PlannerParaLideres.Shared.DTOs.UserDtos;
public class UserViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; } // Define se o usuário está ativo ou desativado
    public DateTime CreatedAt { get; set; } // Data de criação da conta
    public DateTime? LastLogin { get; set; } // Último login do usuário
}