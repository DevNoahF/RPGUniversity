using RpgGame.Controllers.Dto;
using RpgGame.Models;

namespace RpgGame.Services;

public interface IUserService
{
    public void Create(User user);

    public User GetNick(String nick);
    
    public List<User> GetAllUsers();

    public User GetById(Guid id);

    public void Update( UserUpdateRequestDTO dto);

    public void Delete(int id);

}