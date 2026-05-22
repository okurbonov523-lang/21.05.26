using System.Data;
using Domain.DTO;
using Domain.Entities;
using Infrastructure.Persistance.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Service;

public class PostService
{
    private readonly AppDbContext context;

    public PostService(AppDbContext _context)
    {
        context = _context;
    }

    public async Task<List<PostDto>> GetAllAsync()
    {
        return await context.Posts
            .Include(p => p.User)
            .Include(p => p.Comments)
            .Select(p => new PostDto
            {
                Id = p.Id,
                UserId = p.UserId,
                UserName = p.User.UserName,
                Content = p.Content,
                CreatedAt = p.Createdat,
                CommentCount = p.Comments.Count
            })
            .ToListAsync();
    }

    public async Task<PostDto?> GetByIdAsync(int id)
    {
        return await context.Posts
            .Include(p => p.User)
            .Include(p => p.Comments)
            .Where(p => p.Id == id)
            .Select(p => new PostDto
            {
                Id = p.Id,
                UserId = p.UserId,
                UserName = p.User.UserName,
                Content = p.Content,
                CreatedAt = p.Createdat,
                CommentCount = p.Comments.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreatePostDto dto)
    {
        var post = new Post
        {
            UserId = dto.UserId,
            Content = dto.Content,
            Createdat = DateTime.UtcNow
        };

        context.Posts.Add(post);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdatePostDto dto)
    {
        var post = await context.Posts.FindAsync(id);
        if (post == null) return false;

        post.UserId = dto.UserId;
        post.Content = dto.Content;

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var post = await context.Posts.FindAsync(id);
        if (post == null) return false;

        context.Posts.Remove(post);
        await context.SaveChangesAsync();
        return true;
    }
    public async Task<List<LatestPostDto>> GetLatestPostsAsync()
    {
        var allPosts = await context.Posts
            .Include(p => p.User)
            .ToListAsync();

        var result = allPosts
            .OrderByDescending(p => p.Createdat)
            .Take(5)
            .Select(p => new LatestPostDto
            {
                Content = p.Content,
                Username = p.User.UserName,
                CreatedAt = p.Createdat
            })
            .ToList();

        return result;
    }

    public async Task<List<UserRecentPostDto>> GetUserRecentPostsAsync(int userId)
    {
        var allPosts = await context.Posts
            .Include(p => p.User)
            .ToListAsync();

        var result = allPosts
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.Createdat)
            .Take(5)
            .Select(p => new UserRecentPostDto
            {
                Content = p.Content,
                CreatedAt = p.Createdat,
                Username = p.User.UserName
            })
            .ToList();

        return result;
    }

    public async Task<List<HighCommentPostDto>> GetHighCommentPostsAsync()
    {
        var allPosts = await context.Posts
            .Include(p => p.User)
            .Include(p => p.Comments)
            .ToListAsync();

        var result = allPosts
            .Where(p => p.Comments.Count > 10)
            .Select(p => new HighCommentPostDto
            {
                Content = p.Content,
                Username = p.User.UserName,
                CommentCount = p.Comments.Count
            })
            .OrderByDescending(p => p.CommentCount)
            .ToList();

        return result;
    }
}
