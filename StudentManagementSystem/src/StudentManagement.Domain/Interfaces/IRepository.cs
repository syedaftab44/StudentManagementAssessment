namespace StudentManagement.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task AddAsync(T entity);
    void Update(T entity);
    IQueryable<T> AsQueryable();
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
