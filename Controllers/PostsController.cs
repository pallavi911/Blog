
using BlogApi.DTOs;
using BlogApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IPostService _posts;

    public PostsController(IPostService posts) => _posts = posts;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _posts.GetPublishedPostsAsync());

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var post = await _posts.GetPostBySlugAsync(slug);
        return post is null ? NotFound() : Ok(post);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreatePostDto dto)
    {
        var userId = GetCurrentUserId();
        var post = await _posts.CreatePostAsync(dto, userId);
        return CreatedAtAction(nameof(GetBySlug), new { slug = post.Slug }, post);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, UpdatePostDto dto)
    {
        var post = await _posts.UpdatePostAsync(id, dto, GetCurrentUserId());
        return post is null ? NotFound() : Ok(post);
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _posts.DeletePostAsync(id, GetCurrentUserId());
        return deleted ? NoContent() : NotFound();
    }

    private int GetCurrentUserId()
        => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}