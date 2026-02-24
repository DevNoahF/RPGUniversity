namespace RpgGame.Models;

public class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public BaseEntity()
    {
        this.Id = Guid.NewGuid();
        this.CreatedAt = DateTime.Now;
        
    }
}