using RpgGame.Controllers.Dto;
using RpgGame.Models;
using RpgGame.Repository;

namespace RpgGame.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public void Create(User user)
    {
        try
        {
            if (user == null)
            {
                throw new ("coloque as informações validas!!!");
            }
            User userOld = this._userRepository.Find

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
       
    }

    public User GetNick(string nick)
    {
        if (string.IsNullOrWhiteSpace(nick))
            return null;

        return _userRepository.FindByNick(nick);
    }

    public List<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }

    public User GetById(Guid id)
    {
        if (id != Guid.Empty)
        {
            return _userRepository.FindById(id);

        }
    }

    public void Update(UserUpdateRequestDTO dto)
    {
        if (dto == null)
            throw new ArgumentNullException(nameof(dto));

        var existing = _userRepository.FindById(dto.Id);
        if (existing == null)
            throw new KeyNotFoundException("Usuário não encontrado");

        if (!string.IsNullOrWhiteSpace(dto.nick))
            existing.Nick = dto.nick;

        _userRepository.Update(existing);
    }

    public void Delete(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Id inválido", nameof(id));

        var existing = _userRepository.FindById(id);
        if (existing == null)
            throw new KeyNotFoundException("Usuário não encontrado");

        _userRepository.Delete(id);
    }
}