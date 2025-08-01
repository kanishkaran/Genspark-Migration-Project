using E_CommerceAPI.DTOs.News;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Interfaces.IServices
{
    public interface INewsService
    {
        Task<ICollection<News>> GetAllNews(int page, int pageSize);
        Task<News> GetNewsById(int id);
        Task<News> AddNews(NewsAddRequestDto dto);
        Task<News> UpdateNews(int id, NewsUpdateRequestDto dto);
        Task DeleteNews(int id);
        Task<string> ExportNewsToCsv();
        Task<byte[]> ExportNewsToExcel();
    }
}