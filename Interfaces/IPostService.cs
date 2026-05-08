using BlogApi.DTOs;

namespace BlogApi.Interfaces
{
    public interface IPostService
    {
        Task<IEnumerable<PostDto>> GetPublishedPostsAsync();
        Task<PostDto?> GetPostBySlugAsync(string slug);
        Task<PostDto> CreatePostAsync(CreatePostDto dto, int authorId);
        Task<PostDto?> UpdatePostAsync(int id, UpdatePostDto dto, int requesterId);
        Task<bool> DeletePostAsync(int id, int requesterId);
    }
}
