using Domain.DTO;
using Infrastructure.Service;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/users")]
public class UserController
{
    private readonly UserService userService;

    public UserController(UserService service)
    {
        userService = service;
    }

    [HttpGet]
    public async Task<List<UserDto>> GetAll()
    {
        return await userService.GetAllAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<UserDto?> GetById(int id)
    {
        return await userService.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<bool> Create(CreateUserDTO dTO)
    {
        return await userService.CreateAsync(dTO);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> Update(int id, UpdateUserDTO dTO)
    {
        return await userService.UpdateAsync(id, dTO);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> Delete(int id)
    {
        return await userService.DeleteAsync(id);
    }

    [HttpGet("new-registrations")]
    public async Task<List<NewRegistrationDto>> GetNewRegistrations()
    {
        return await userService.GetNewRegistrationsAsync();
    }

    [HttpGet("active-posters")]
    public async Task<List<ActivePosterDto>> GetActivePosters()
    {
        return await userService.GetActivePostersAsync();
    }

    [HttpGet("recently-active")]
    public async Task<List<RecentlyActiveUserDto>> GetRecentlyActiveUsers()
    {
        return await userService.GetRecentlyActiveUsersAsync();
    }


    [HttpGet("high-interaction")]
    public async Task<List<HighUserDto>> GetHighInteractionUsers()
    {
        return await userService.GetHighInteractionUsersAsync();
    }

}
