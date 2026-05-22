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
            Bio = dTO.Bio,
            JoinDate = dTO.JoinDate
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateUserDTO dTO)
    {
        var user = await context.Users.FindAsync(id);
        if (user == null) return false;
        user.UserName = dTO.UserName;
        user.Email = dTO.Email;
        user.Bio = dTO.Bio;
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await context.Users.FindAsync(id);
        if (user == null) return false;
        context.Users.Remove(user);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<NewRegistrationDto>> GetNewRegistrationsAsync()
    {
        var fourteenDaysAgo = DateTime.UtcNow.AddDays(-14);

        var allUsers = await context.Users.ToListAsync();

        var result = allUsers
            .Where(u => u.JoinDate >= fourteenDaysAgo)
            .Select(u => new NewRegistrationDto
            {
                Username = u.UserName,
                Email = u.Email,
                JoinDate = u.JoinDate
            })
            .ToList();

        return result;
    }

    public async Task<List<ActivePosterDto>> GetActivePostersAsync()
    {
        var allUsers = await context.Users
            .Include(u => u.Posts)
            .ToListAsync();

        var result = allUsers
            .Where(u => u.Posts.Any())
            .Select(u => new ActivePosterDto
            {
                Username = u.UserName,
                PostCount = u.Posts.Count
            })
            .ToList();

        return result;
    }

    public async Task<List<RecentlyActiveUserDto>> GetRecentlyActiveUsersAsync()
    {
        var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);

        var allUsers = await context.Users
            .Include(u => u.Posts)
            .ToListAsync();

        var result = allUsers
            .Where(u => u.Posts.Any(p => p.Createdat >= sevenDaysAgo))
            .Select(u => new RecentlyActiveUserDto
            {
                Username = u.UserName,
                LastPostDate = u.Posts
                    .Where(p => p.Createdat >= sevenDaysAgo)
                    .Max(p => p.Createdat),
                PostCount = u.Posts.Count(p => p.Createdat >= sevenDaysAgo)
            })
            .ToList();

        return result;
    }

    public async Task<List<TopCreatorDto>> GetTopCreatorsAsync()
    {
        var allUsers = await context.Users
            .Include(u => u.Posts)
            .ToListAsync();

        var result = allUsers
            .Select(u => new TopCreatorDto
            {
                Username = u.UserName,
                PostCount = u.Posts.Count
            })
            .OrderByDescending(u => u.PostCount)
            .Take(5)
            .ToList();

        return result;
    }

    public async Task<List<HighUserDto>> GetHighInteractionUsersAsync()
    {
        var allUsers = await context.Users
            .Include(u => u.Posts)
                .ThenInclude(p => p.Comments)
            .ToListAsync();

        var result = allUsers
            .Where(u => u.Posts.Any())
            .Select(u => new HighUserDto
            {
                Username = u.UserName,
                PostCount = u.Posts.Count,
                AvgCommentsPerPost = u.Posts.Average(p => p.Comments.Count)
            })
            .Where(u => u.AvgCommentsPerPost > 5)
            .OrderByDescending(u => u.AvgCommentsPerPost)
            .ToList();

        return result;
    }
}
