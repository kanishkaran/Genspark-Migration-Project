using E_CommerceAPI.DTOs.Colors;
using E_CommerceAPI.Interfaces;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Services
{
    public class ColorService : IColorService
    {
        private readonly IRepository<int, Color> _colorRepository;

        public ColorService(IRepository<int, Color> colorRepo)
        {
            _colorRepository = colorRepo;
        }

        // Get all colors in a paginated format
        public async Task<ICollection<Color>> GetAllColors(int page, int pageSize)
        {
            var allColors = await _colorRepository.GetAllAsync();
            if (allColors.Count() == 0)
                throw new Exception("No Colors in the database");

            var paginated = allColors.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return paginated;
        }
        
        // Get Color By Id
        public async Task<Color> GetColorById(int id)
        {
            var color = await _colorRepository.GetByIdAsync(id);
            return color;
        }

        // Check Existing color and add new color
        public async Task<Color> AddColor(ColorAddRequestDto dto)
        {
            if (dto.ColorName.Length == 0)
                throw new Exception("Provide Valid color name");

            var allColors = await _colorRepository.GetAllAsync();

            if (allColors.Any(c => c.Name.Equals(dto.ColorName, StringComparison.CurrentCultureIgnoreCase)))
            {
                throw new Exception($"Color with name: {dto.ColorName} already exists");
            }

            var newColor = new Color
            {
                Name = dto.ColorName
            };

            return await _colorRepository.AddAsync(newColor);

        }


        // Delete Color by Id
        public async Task DeleteColor(int id)
        {
            await _colorRepository.DeleteAsync(id);
        }
    }
}