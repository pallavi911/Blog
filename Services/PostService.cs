using BlogApi.DTOs;
using BlogApi.Interfaces;
using Microsoft.Extensions.Logging;


public class PostService : IPostService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<PostService> _logger;

    public PostService(IUnitOfWork uow, ILogger<PostService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<IEnumerable<PostDto>> GetPublishedPostsAsync()
    {
        try
        {
            var posts = await _uow.Posts.GetPublishedAsync();
            return posts.Select(ToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving published posts.");
            return Enumerable.Empty<PostDto>();
        }
    }

    public async Task<PostDto?> GetPostBySlugAsync(string slug)
    {
        try
        {
            var post = await _uow.Posts.GetBySlugAsync(slug);
            return post is null ? null : ToDto(post);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving post with slug '{Slug}'.", slug);
            return null;
        }
    }

    public async Task<PostDto?> CreatePostAsync(CreatePostDto dto, int authorId)
    {
        try
        {
            var post = new BlogApi.Entities.Post
            {
                Title = dto.Title,
                Content = dto.Content,
                Slug = GenerateSlug(dto.Title),
                AuthorId = authorId,
                IsPublished = dto.IsPublished
            };

            await _uow.Posts.AddAsync(post);
            await _uow.SaveChangesAsync();

            var created = await _uow.Posts.GetByIdAsync(post.Id);
            return ToDto(created!);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating a post for AuthorId {AuthorId}.", authorId);
            return null;
        }
    }

    public async Task<PostDto?> UpdatePostAsync(int id, UpdatePostDto dto, int requesterId)
    {
        try
        {
            var post = await _uow.Posts.GetByIdAsync(id);
            if (post is null || post.AuthorId != requesterId)
            {
                _logger.LogWarning(
                    "Update failed: Post {PostId} not found or RequesterId {RequesterId} is not the author.",
                    id, requesterId);
                return null;
            }

            if (dto.Title is not null) { post.Title = dto.Title; post.Slug = GenerateSlug(dto.Title); }
            if (dto.Content is not null) post.Content = dto.Content;
            if (dto.IsPublished.HasValue) post.IsPublished = dto.IsPublished.Value;
            post.UpdatedAt = DateTime.UtcNow;

            _uow.Posts.Update(post);
            await _uow.SaveChangesAsync();
            return ToDto(post);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while updating Post {PostId} for RequesterId {RequesterId}.", id, requesterId);
            return null;
        }
    }

    public async Task<bool> DeletePostAsync(int id, int requesterId)
    {
        try
        {
            var post = await _uow.Posts.GetByIdAsync(id);
            if (post is null || post.AuthorId != requesterId)
            {
                _logger.LogWarning(
                    "Delete failed: Post {PostId} not found or RequesterId {RequesterId} is not the author.",
                    id, requesterId);
                return false;
            }

            _uow.Posts.Remove(post);
            await _uow.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting Post {PostId} for RequesterId {RequesterId}.", id, requesterId);
            return false;
        }
    }

    private static PostDto ToDto(BlogApi.Entities.Post p) =>
        new(p.Id, p.Title, p.Slug, p.Content, p.IsPublished, p.CreatedAt, p.Author?.Username ?? "Unknown");

    private static string GenerateSlug(string title) =>
        title.ToLower().Replace(" ", "-").Replace("'", "").Trim();
}