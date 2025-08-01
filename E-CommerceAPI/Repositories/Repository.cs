using E_CommerceAPI.contexts;
using E_CommerceAPI.Interfaces;

namespace E_CommerceAPI.Repositories
{
    public abstract class Repository<K, T> : IRepository<K, T> where T : class
    {
        protected readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        public abstract Task<T> GetByIdAsync(K id);
        public abstract Task<IEnumerable<T>> GetAllAsync();
        public async Task<T> AddAsync(T item)
        {
            _context.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }


        public async Task<T> UpdateAsync(K id, T item)
        {
            var oldItem = await GetByIdAsync(id);
            _context.Entry(oldItem).CurrentValues.SetValues(item);

            await _context.SaveChangesAsync();
            return item;
        }
        

        public async Task DeleteAsync(K id)
        {
            var oldItem = await GetByIdAsync(id);

            _context.Remove(oldItem);
           await _context.SaveChangesAsync();
        }
    }
}