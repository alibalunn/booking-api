using BookingManagementSystem.Application.DTOs.Requests.ProductRequest;
using BookingManagementSystem.Application.DTOs.Responses;

namespace BookingManagementSystem.Application.Interfaces.Managers
{
    public interface IProductManager
    {
        public Task AddProductAsync(ProductRequestDto product);
        public Task RemoveProductAsync(int id);
        public Task UpdateProductAsync(int id, ProductRequestDto product);
        public Task<ProductResponseDto> GetProductByIdAsync(int id);
        public Task<ICollection<ProductResponseDto>> GetFilteredProductsAsync(ProductFilterRequestDto productFilter);
        public Task DecreaseProductQuantity(int id, int quantity);
        public Task IncreaseProductQuantity(int id, int quantity);
    }
}
