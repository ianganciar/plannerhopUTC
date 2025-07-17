namespace PlannerParaLideres.Shared.DTOs.UserDtos;
public class UpdateUserProfilePasswordInputModel
{    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}