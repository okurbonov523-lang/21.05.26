using Domain.DTO;
using Domain.Entities;
using Infrastructure.Persistance;
using Infrastructure.Persistance.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Service;

public class UserService
{
    private readonly AppDbContext context;

    public UserService(AppDbContext _context)
    {
        context = _context;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        return await context.Users
        .Select(u => new UserDto
        {
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            PostCount = u.Posts.Count
        })
        .ToListAsync();
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        return await context.Users
        .Where(u => u.Id == id)
        .Select(u => new UserDto
        {
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            PostCount = u.Posts.Count
        })
        .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateUserDTO dTO)
    {
        var user = new User
        {
            UserName = dTO.UserName,
            Email = dTO.Email,
            Bio = dTO.Bio
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateUserDTO dTO)
    {
        var user = await context.Users.FindAsync(id);
        if(user == null) return false;
        user.UserName = dTO.UserName;
        user.Email = dTO.Email;
        user.Bio = dTO.Bio;
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await context.Users.FindAsync(id);
        if(user == null) return false;
        context.Users.Remove(user);
        await context.SaveChangesAsync();
        return true;
    }
}
