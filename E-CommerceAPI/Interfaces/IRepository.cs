

namespace E_CommerceAPI.Interfaces
{
    public interface IRepository<K, T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(K id);
        Task<T> AddAsync(T item);
        Task<T> UpdateAsync(K id, T item);
        Task DeleteAsync(K id);

    }

}