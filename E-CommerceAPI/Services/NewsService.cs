using E_CommerceAPI.DTOs.News;
using E_CommerceAPI.Interfaces;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;
using E_CommerceAPI.Repositories;
using System.Text;
using System.Globalization;
using ClosedXML.Excel;

namespace E_CommerceAPI.Services
{
    public class NewsService : INewsService
    {
        private readonly IRepository<int, News> _newsRepository;
        private readonly UserRepository _userRepository;

        public NewsService(IRepository<int, News> newsRepo, UserRepository userRepo)
        {
            _newsRepository = newsRepo;
            _userRepository = userRepo;
        }

        public async Task<ICollection<News>> GetAllNews(int page, int pageSize)
        {
            var newsList = await _newsRepository.GetAllAsync();
            if (!newsList.Any())
                throw new Exception("No news found.");

            return newsList.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }

        public async Task<News> GetNewsById(int id)
        {
            var news = await _newsRepository.GetByIdAsync(id);
            return news;
        }

        public async Task<News> AddNews(NewsAddRequestDto dto)
        {
            var user = await _userRepository.GetByIdAsync(dto.UserId ?? 0);

            var news = new News
            {
                UserId = user.UserId,
                Title = dto.Title,
                ShortDescription = dto.ShortDescription,
                Content = dto.Content,
                CreatedDate = DateTime.UtcNow,
                Status = dto.Status
            };

            if (dto.Image != null)
                news.Image = await SaveImageAsync(dto.Image);

            return await _newsRepository.AddAsync(news);
        }

        public async Task<News> UpdateNews(int id, NewsUpdateRequestDto dto)
        {
            var news = await _newsRepository.GetByIdAsync(id);
            if (news == null)
                throw new KeyNotFoundException($"News with Id {id} not found.");

            news.Title = dto.Title;
            news.ShortDescription = dto.ShortDescription;
            news.Content = dto.Content;
            if (dto.Image != null)
                news.Image = await SaveImageAsync(dto.Image);

            return await _newsRepository.UpdateAsync(id, news);
        }

        public async Task DeleteNews(int id)
        {
            await _newsRepository.DeleteAsync(id);
        }

        private static async Task<string> SaveImageAsync(IFormFile image)
        {
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/News");
            if (!Directory.Exists(uploadsDir))
                Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid()}_{image.FileName}";
            var filePath = Path.Combine("wwwroot/uploads/News", fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return filePath;
        }

        public async Task<string> ExportNewsToCsv()
        {
            var newsList = await _newsRepository.GetAllAsync();
            var sb = new StringBuilder();
            sb.AppendLine("\"NewsId\",\"Title\",\"ShortDescription\",\"CreatedDate\",\"Status\"");
            foreach (var news in newsList)
            {
                sb.AppendLine($"\"{news.NewsId}\",\"{news.Title}\",\"{news.ShortDescription}\",\"{news.CreatedDate?.ToString("s", CultureInfo.InvariantCulture)}\",\"{news.Status}\"");
            }
            return sb.ToString();
        }

        public async Task<byte[]> ExportNewsToExcel()
        {
            var newsList = await _newsRepository.GetAllAsync();
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("News");
                worksheet.Cell(1, 1).Value = "NewsId";
                worksheet.Cell(1, 2).Value = "Title";
                worksheet.Cell(1, 3).Value = "ShortDescription";
                worksheet.Cell(1, 4).Value = "CreatedDate";
                worksheet.Cell(1, 5).Value = "Status";

                int row = 2;
                foreach (var news in newsList)
                {
                    worksheet.Cell(row, 1).Value = news.NewsId;
                    worksheet.Cell(row, 2).Value = news.Title;
                    worksheet.Cell(row, 3).Value = news.ShortDescription;
                    worksheet.Cell(row, 4).Value = news.CreatedDate?.ToString("s", CultureInfo.InvariantCulture);
                    worksheet.Cell(row, 5).Value = news.Status;
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}