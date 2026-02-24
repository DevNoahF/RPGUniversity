namespace RpgGame.Models;

public class User : BaseEntity
{
    public Guid Id { get; set; }
    public String Nick { get; set; }

    public String Name { get; set; }
    
    public String Email { get; set; }
    
    public String Password { get; set; }
    
    public DateTime Created { get; set; }

    public DateTime DeletedAt { get; set; }
    
    public User ()
    {
        Id = Guid.NewGuid();
    }
}