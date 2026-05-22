using Domain.DTO;
using Infrastructure.Service;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/comments")]
public class CommentController
{
    private readonly CommentService commentService;

    public CommentController(CommentService service)
    {
        commentService = service;
    }

    [HttpGet]
    public async Task<List<CommentDto>> GetAll()
    {
        return await commentService.GetAllAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<CommentDto?> GetById(int id)
    {
        return await commentService.GetByIdAsync(id);
    }

    [HttpGet("post/{postId:int}")]
    public async Task<List<CommentDto>> GetByPostId(int postId)
    {
        return await commentService.GetCommentsByPostIdAsync(postId);
    }

    [HttpPost]
    public async Task<bool> Create(CreateCommentDTO dto, int userId, int postId)
    {
        return await commentService.CreateAsync(dto, userId, postId);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> Update(int id, UpdateCommentDTO dto)
    {
        return await commentService.UpdateAsync(id, dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> Delete(int id)
    {
        return await commentService.DeleteAsync(id);
    }

    [HttpGet("recent")]
    public async Task<List<RecentCommentDto>> GetRecentComments()
    {
        return await commentService.GetRecentCommentsAsync();
    }

    [HttpGet("by-post-id/{postId:int}")]
    public async Task<List<PostRecentCommentsDto>> GetRecentCommentsByPostId(int postId)
    {
        return await commentService.GetRecentCommentsByPostIdAsync(postId);
    }

    [HttpGet("long-text")]
    public async Task<List<LongTextCommentDto>> GetLongTextComments()
    {
        return await commentService.GetLongTextCommentsAsync();
    }
}