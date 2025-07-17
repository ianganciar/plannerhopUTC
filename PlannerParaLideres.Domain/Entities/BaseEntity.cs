namespace PlannerParaLideres.Domain.Entities;
public abstract class BaseEntity
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;


    public void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }
    public void Delete()
    {
        IsActive = false;
        SetUpdatedAt();
    }

    public void Activate()
    {
        IsActive = true;
        SetUpdatedAt();
    }
}