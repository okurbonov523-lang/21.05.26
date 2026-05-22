using Domain.DTO;
using Domain.Entities;
using Infrastructure.Persistance;
using Infrastructure.Persistance.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Service;

public class CommentService
{
    private readonly AppDbContext context;

    public CommentService(AppDbContext _context)
    {
        context = _context;
    }

    public async Task<List<CommentDto>> GetAllAsync()
    {
        return await context.Comments
            .Include(c => c.User)
            .Include(c => c.Post)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                UserId = c.UserId,
                UserName = c.User.UserName,
                PostId = c.PostId,
                Text = c.Text,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<CommentDto?> GetByIdAsync(int id)
    {
        return await context.Comments
            .Include(c => c.User)
            .Include(c => c.Post)
            .Where(c => c.Id == id)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                UserId = c.UserId,
                UserName = c.User.UserName,
                PostId = c.PostId,
                Text = c.Text,
                CreatedAt = c.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> CreateAsync(CreateCommentDTO dto, int userId, int postId)
    {
        var comment = new Comment
        {
            UserId = userId,
            PostId = postId,
            Text = dto.Text,
            CreatedAt = DateTime.UtcNow
        };

        context.Comments.Add(comment);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateCommentDTO dto)
    {
        var comment = await context.Comments.FindAsync(id);
        if (comment == null) return false;

        comment.Text = dto.Text;

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var comment = await context.Comments.FindAsync(id);
        if (comment == null) return false;

        context.Comments.Remove(comment);
        await context.SaveChangesAsync();
        return true;
    }


    public async Task<List<CommentDto>> GetCommentsByPostIdAsync(int postId)
    {
        return await context.Comments
            .Include(c => c.User)
            .Where(c => c.PostId == postId)
            .Select(c => new CommentDto
            {
                Id = c.Id,
                UserId = c.UserId,
                UserName = c.User.UserName,
                PostId = c.PostId,
                Text = c.Text,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<List<RecentCommentDto>> GetRecentCommentsAsync()
    {
        var allComments = await context.Comments
            .Include(c => c.User)
            .ToListAsync();

        var result = allComments
            .OrderByDescending(c => c.CreatedAt)
            .Take(5)
            .Select(c => new RecentCommentDto
            {
                Text = c.Text,
                Username = c.User.UserName,
                CreatedAt = c.CreatedAt
            })
            .ToList();

        return result;
    }

    public async Task<List<PostRecentCommentsDto>> GetRecentCommentsByPostIdAsync(int postId)
    {
        var allComments = await context.Comments
            .Include(c => c.User)
            .ToListAsync();

        var result = allComments
            .Where(c => c.PostId == postId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(5)
            .Select(c => new PostRecentCommentsDto
            {
                Text = c.Text,
                Username = c.User.UserName,
                CreatedAt = c.CreatedAt
            })
            .ToList();

        return result;
    }

    public async Task<List<LongTextCommentDto>> GetLongTextCommentsAsync()
    {
        var allComments = await context.Comments
            .Include(c => c.User)
            .ToListAsync();

        var result = allComments
            .Where(c => c.Text.Length > 200)
            .Select(c => new LongTextCommentDto
            {
                Text = c.Text,
                Username = c.User.UserName,
                TextLength = c.Text.Length
            })
            .OrderByDescending(c => c.TextLength)
            .ToList();

        return result;
    }
}