namespace PlannerParaLideres.Domain.Entities.Tips;
public class Tip : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public TipTypeEnum TipType { get; set; } = TipTypeEnum.Daily;
    public DateTime ReferenceDate { get; set; }
}
