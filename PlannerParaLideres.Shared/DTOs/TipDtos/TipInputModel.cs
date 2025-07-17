namespace PlannerParaLideres.Shared.DTOs.TipDtos;
public class TipInputModel
{
    public string Title { get; set; } = string.Empty;
    public TipTypeEnum TipType { get; set; }
    public DateTime ReferenceDate { get; set; }
}

public enum TipTypeEnum
{
    Daily,
    Weekly,
    Monthly,
    MonthlyBook
}