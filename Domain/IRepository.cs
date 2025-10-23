namespace HowToNotMock.Domain;

public interface IRepository<T>
{
  Task<T?> GetByIdAsync(int id);
  Task AddAsync(T entity);
  Task<IReadOnlyList<T>> ListAsync();
}