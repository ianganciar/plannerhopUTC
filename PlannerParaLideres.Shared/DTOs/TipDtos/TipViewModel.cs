namespace PlannerParaLideres.Shared.DTOs.TipDtos;
public class TipViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public TipTypeEnum TipType { get; set; }
    public DateTime ReferenceDate { get; set; }
}