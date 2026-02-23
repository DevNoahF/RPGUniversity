using RpgGame.Controllers.Dto;
using RpgGame.Models;

namespace RpgGame.Services;

public class UserService : IUserService
{
    public void Create(User user)
    {
        
    }

    public User GetNick(string nick)
    {
        throw new NotImplementedException();
    }

    public List<User> GetAllUsers()
    {
        throw new NotImplementedException();
    }

    public User GetById(int id)
    {
        throw new NotImplementedException();
    }

    public void Update(UserUpdateRequestDTO dto)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }
}