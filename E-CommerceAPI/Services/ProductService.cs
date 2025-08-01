using E_CommerceAPI.DTOs.Products;
using E_CommerceAPI.Interfaces;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.models;
using E_CommerceAPI.Repositories;

namespace E_CommerceAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<int, Product> _productRepository;
        private readonly IRepository<int, Category> _categoryRepo;
        private readonly IRepository<int, Color> _colorRepo;
        private readonly IRepository<int, Model> _modelRepo;
        private readonly UserRepository _userRepository;

        public ProductService(IRepository<int, Product> productRepo,
                              IRepository<int, Category> categoryRepo,
                              IRepository<int, Color> colorRepo,
                              IRepository<int, Model> modelRepo,
                              UserRepository userRepository)
        {
            _productRepository = productRepo;

            _categoryRepo = categoryRepo;
            _colorRepo = colorRepo;
            _modelRepo = modelRepo;
            _userRepository = userRepository;
        }


        public async Task<ProductAddResponseDto> AddProduct(ProductAddRequestDto addRequestDto)
        {
            var allProducts = await _productRepository.GetAllAsync();

            if (allProducts.Any(p => p.ProductName.Equals(addRequestDto.ProductName, StringComparison.CurrentCultureIgnoreCase)))
                throw new Exception($"Product with name: {addRequestDto.ProductName} already exists");


            var product = new Product();
            product = await MapDto(product, addRequestDto);

            var imagePath = addRequestDto.Image != null ? await SaveImageAsync(addRequestDto.Image) : string.Empty;
            product.Image = imagePath;
            var addedProduct = await _productRepository.AddAsync(product);

            return new ProductAddResponseDto
            {
                ProductId = addedProduct.ProductId,
                ProductName = addedProduct.ProductName,
                Price = addedProduct.Price,
                Image = addedProduct.Image,
                Category = addedProduct.Category!.Name,
                Color = addedProduct.Color!.Name,
                Model = addedProduct.Model!.Name,
                User = addedProduct.User!.UserName,
                SellStartDate = addedProduct.SellStartDate,
                SellEndDate = addedProduct.SellEndDate
            };
        }

        private static async Task<string> SaveImageAsync(IFormFile image)
        {
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/Products");
            if (!Directory.Exists(uploadsDir))
                Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid()}_{image.FileName}";
            var filePath = Path.Combine("uploads/Products", fileName);

            using (var stream = new FileStream(uploadsDir + $"/{fileName}", FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return filePath;
        }

        public async Task DeleteProduct(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Product with Id: {id} was not found");

            await _productRepository.DeleteAsync(id);
        }

        public async Task<ICollection<ProductAddResponseDto>> GetAllProducts(int page, int pageSize)
        {
            var products = await _productRepository.GetAllAsync();
            return [.. products
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new ProductAddResponseDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Price = p.Price,
                Image = p.Image,
                Category = p.Category!.Name,
                Color = p.Color!.Name,
                Model = p.Model!.Name,
                User = p.User!.UserName,
                SellStartDate = p.SellStartDate,
                SellEndDate = p.SellEndDate
            })];
        }

        public async Task<ProductAddResponseDto> GetProductById(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Product with Id: {id} was not found");

            return new ProductAddResponseDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                Image = product.Image,
                Category = product.Category!.Name,
                Color = product.Color!.Name,
                Model = product.Model!.Name,
                User = product.User!.UserName,
                SellStartDate = product.SellStartDate,
                SellEndDate = product.SellEndDate
            };
        }


        public async Task<ProductAddResponseDto> UpdateProduct(int id, ProductAddRequestDto addRequestDto)
        {
            var product = await _productRepository.GetByIdAsync(id);

            product = await MapDto(product, addRequestDto);
            if (addRequestDto.Image != null)
                product.Image = await SaveImageAsync(addRequestDto.Image);

            var updatedProduct = await _productRepository.UpdateAsync(product.ProductId, product);

            return new ProductAddResponseDto
            {
                ProductId = updatedProduct.ProductId,
                ProductName = updatedProduct.ProductName,
                Price = updatedProduct.Price,
                Image = updatedProduct.Image,
                Category = updatedProduct.Category!.Name,
                Color = updatedProduct.Color!.Name,
                Model = updatedProduct.Model!.Name,
                User = updatedProduct.User!.UserName,
                SellStartDate = updatedProduct.SellStartDate,
                SellEndDate = updatedProduct.SellEndDate
            };
        }


        private async Task<Product> MapDto(Product product, ProductAddRequestDto addRequestDto)
        {

            var category = await _categoryRepo.GetByIdAsync(addRequestDto.CategoryId);
            var color = await _colorRepo.GetByIdAsync(addRequestDto.ColorId);
            var model = await _modelRepo.GetByIdAsync(addRequestDto.ModelId);
            var user = await _userRepository.GetByIdAsync(addRequestDto.UserId);

            product.ProductName = addRequestDto.ProductName;
            product.Price = addRequestDto.Price;
            product.UserId = user.UserId;
            product.CategoryId = category.CategoryId;
            product.ColorId = color.ColorId;
            product.ModelId = model.ModelId;
            product.SellStartDate = addRequestDto.SellStartDate;
            product.SellEndDate = addRequestDto.SellEndDate;


            return product;
        }
    }
}