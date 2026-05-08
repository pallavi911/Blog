namespace BlogApi.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IPostRepository Posts { get; }
        IRepository<Entities.User> Users { get; }
        Task<int> SaveChangesAsync();
    }
}
