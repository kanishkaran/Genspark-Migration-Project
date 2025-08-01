

using E_CommerceAPI.contexts;
using E_CommerceAPI.models;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceAPI.Repositories
{
    public class NewsRepository(AppDbContext context) : Repository<int, News>(context)
    {
        public override async Task<IEnumerable<News>> GetAllAsync()
        {
            var allNews = await _context.News.OrderBy(news => news.Title)
                                        // .Include(n => n.User)
                                        .ToListAsync();
            return allNews;
        }

        public override async Task<News> GetByIdAsync(int id)
        {
            var news = await _context.News.Include(n => n.User)
                                        .SingleOrDefaultAsync(news => news.NewsId == id) ??
                                        throw new KeyNotFoundException($"News with Id {id} was not found");
            return news;
        }
    }
}