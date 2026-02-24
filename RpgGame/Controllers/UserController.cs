using Microsoft.AspNetCore.Mvc;
using RpgGame.Controllers.Dto;
using RpgGame.Models;
using RpgGame.Services;

namespace RpgGame.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    
    private readonly IUserService _userService;

    public UserController(IUserService service)
    {
        _userService = service;
    }


    [HttpGet]
    public IActionResult GetUsers()
    {
        List<User> listUser = _userService.GetAllUsers();
        return Ok(listUser);
        
    }

    [HttpGet("{id}")]
    public IActionResult GetUserById(Guid id)
    {
        User user = _userService.GetById(id);
        return Ok(user);
    }

    [HttpPost]
    public IActionResult CreateUser([FromBody] User user)
    {
        _userService.Create(user);
        return Created();

    }

    [HttpPut]
    public IActionResult UpdateUser([FromBody] UserUpdateRequestDTO dto)
    {
        _userService.Update(dto);
        return NoContent();
    }

    [HttpDelete]
    public IActionResult DeleteUser(int id)
    {
        _userService.Delete(id);
        return NoContent();
    }
    
    
    
    
  
    
}