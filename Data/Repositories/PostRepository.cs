using BlogApi.Entities;
using BlogApi.Infrastructure.Data;
using BlogApi.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlogApi.Data.Repositories
{
    public class PostRepository : GenericRepository<Post>, IPostRepository
    {
        public PostRepository(AppDbContext context) : base(context) { }

        public async Task<Post?> GetBySlugAsync(string slug)
            => await _dbSet.Include(p => p.Author)
                           .FirstOrDefaultAsync(p => p.Slug == slug);

        public async Task<IEnumerable<Post>> GetPublishedAsync()
            => await _dbSet.Include(p => p.Author)
                           .Where(p => p.IsPublished)
                           .OrderByDescending(p => p.CreatedAt)
                           .ToListAsync();

        public async Task<IEnumerable<Post>> GetByAuthorAsync(int authorId)
            => await _dbSet.Where(p => p.AuthorId == authorId)
                           .OrderByDescending(p => p.CreatedAt)
                           .ToListAsync();
    }
}
