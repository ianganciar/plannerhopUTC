namespace PlannerParaLideres.Shared.DTOs.ErrorDtos;
public class ErrorMessageDto
{
    public string Message { get; set; } = string.Empty;
    public List<string> Details { get; set; } = [];
}