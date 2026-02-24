namespace RpgGame.Models;

public class Characters : BaseEntity
{
    public Guid Id { get; set; }
    
    public int Idade { get; set; }
    
    public String Name { get; set; }
    
    public String Description { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime? DeletedAt { get; set; }
}