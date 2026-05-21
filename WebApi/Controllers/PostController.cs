using Domain.DTO;
using Infrastructure.Service;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/posts")]
public class PostController
{
    private readonly PostService postService;

    public PostController(PostService service)
    {
        postService = service;
    }

    [HttpGet]
    public async Task<List<PostDto>> GetAll()
    {
        return await postService.GetAllAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<PostDto?> GetById(int id)
    {
        return await postService.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<bool> Create(CreatePostDto dto)
    {
        return await postService.CreateAsync(dto);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> Update(int id, UpdatePostDto dto)
    {
        return await postService.UpdateAsync(id, dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> Delete(int id)
    {
        return await postService.DeleteAsync(id);
    }
}