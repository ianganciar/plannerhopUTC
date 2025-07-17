namespace PlannerParaLideres.Shared.DTOs.GoogleCalendarDtos;

public class GoogleConnectionStatusDto
{
    public bool IsConnected { get; set; } = false;
    public string GoogleEmail { get; set; } = string.Empty;
}