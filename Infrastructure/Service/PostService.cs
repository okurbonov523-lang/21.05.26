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

    public async Task<List<LatestPostsDto>> GetLatestPostsDtosAsync()
    {
        var allPosts = await context.Posts.ToListAsync();

        for(int i=0; i<allPosts.Count -1; i++)
        {
            for (int j = i + 1; j<allPosts.Count; j++)
            {
                if(allPosts[i].Createdat < allPosts[j].Createdat)
                {
                    var temp = allPosts[i];
                    allPosts[i] = allPosts[j];
                    allPosts[j] = temp;
                }
            }
        }
    }
}
