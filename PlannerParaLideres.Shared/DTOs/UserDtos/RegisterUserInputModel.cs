namespace PlannerParaLideres.Shared.DTOs.UserDtos;
public class RegisterUserInputModel
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsAdmin { get; set; } = false;
}