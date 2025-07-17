namespace PlannerParaLideres.Shared.DTOs.DayFocusDtos;

public class DayFocusInputModel
{
    public string Title { get; set; } = string.Empty;
    public DateTime ReferenceDate { get; set; } // Deve representar um único dia
}
