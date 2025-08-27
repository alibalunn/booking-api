using BookingManagementSystem.Application.DTOs.Requests.ProductRequest;
using BookingManagementSystem.Application.DTOs.Responses;

namespace BookingManagementSystem.Application.Interfaces.Services.ProductService
{
    public interface IProductService
    {
        public Task AddAsync(ProductRequestDto product);
        public Task RemoveAsync(int id);
        public Task UpdateAsync(int id, ProductRequestDto product);
        public Task<ProductResponseDto> GetProductByIdAsync(int id);
        public Task<ICollection<ProductResponseDto>> GetFilteredProductsAsync(ProductFilterRequestDto filter);
    }
}
