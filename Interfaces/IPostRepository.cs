using BlogApi.Entities;

namespace BlogApi.Interfaces
{
    public interface IPostRepository : IRepository<Post>
    {
        Task<Post?> GetBySlugAsync(string slug);
        Task<IEnumerable<Post>> GetPublishedAsync();
        Task<IEnumerable<Post>> GetByAuthorAsync(int authorId);
    }
}
