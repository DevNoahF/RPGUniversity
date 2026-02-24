using RpgGame.Dto.CharacterDtos;

namespace RpgGame.Repository.Characters;

public interface ICharacterRepository
{
    public void Create(CharacterCreateRequestDTO dto);
    
    public List<Models.Characters>  GetAll();
    
    public Models.Characters GetById(Guid id);

    public void Update(CharacterCreateRequestDTO dto);
    
    public void Delete(Guid id);


}