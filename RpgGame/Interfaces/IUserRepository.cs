using RpgGame.Controllers.Dto;
using RpgGame.Models;

namespace RpgGame.Repository;

public interface IUserRepository
{
    public void Create(User user);

    public User GetNick(String nick);
    
    public List<User> GetAllUsers();

    public User GetByEmail(String email);

    public User FindById(int id);

    public User Update( UserUpdateRequestDTO dto);

    public void Delete(int id);
}