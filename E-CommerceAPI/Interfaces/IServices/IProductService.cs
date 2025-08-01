using E_CommerceAPI.DTOs.Products;

namespace E_CommerceAPI.Interfaces.IServices
{
    public interface IProductService
    {
        Task<ProductAddResponseDto> GetProductById(int id);
        Task<ICollection<ProductAddResponseDto>> GetAllProducts(int page, int pageSize);
        Task<ProductAddResponseDto> AddProduct(ProductAddRequestDto addRequestDto);
        Task<ProductAddResponseDto> UpdateProduct(int id, ProductAddRequestDto addRequestDto);
        Task DeleteProduct(int id);
    }
}