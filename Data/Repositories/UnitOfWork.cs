using BlogApi.Entities;
using BlogApi.Infrastructure.Data;
using BlogApi.Interfaces;

namespace BlogApi.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IPostRepository Posts { get; }
        public IRepository<User> Users { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Posts = new PostRepository(context);
            Users = new GenericRepository<User>(context);
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}
