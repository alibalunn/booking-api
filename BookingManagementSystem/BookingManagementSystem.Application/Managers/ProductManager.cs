using BookingManagementSystem.Application.DTOs.Requests.ProductRequest;
using BookingManagementSystem.Application.DTOs.Responses;
using BookingManagementSystem.Application.Interfaces.Managers;
using BookingManagementSystem.Application.Interfaces.Services.ProductService;
using BookingManagementSystem.Application.Interfaces.Services.StockService;

namespace BookingManagementSystem.Application.Managers
{
    public class ProductManager : IProductManager
    {
        private readonly IProductService _productService;
        private readonly IStockService _stockService;
        public ProductManager(IProductService productService)
        {
            _productService = productService;
        }
        public async Task AddProductAsync(ProductRequestDto product)
        {
            await _productService.AddAsync(product);
        }

        public async Task DecreaseProductQuantity(int id, int quantity)
        {
            await _stockService.DecreaseStockAmountAsync(id, quantity);
        }

        public async Task<ICollection<ProductResponseDto>> GetFilteredProductsAsync(ProductFilterRequestDto productFilter)
        {
            return await _productService.GetFilteredProductsAsync(productFilter);
        }

        public async Task<ProductResponseDto> GetProductByIdAsync(int id)
        {
            return await _productService.GetProductByIdAsync(id);
        }

        public async Task IncreaseProductQuantity(int id, int quantity)
        {
            await _stockService.IncreaseStockAmountAsync(id, quantity);
        }

        public async Task RemoveProductAsync(int id)
        {
            await _productService.RemoveAsync(id);
        }

        public async Task UpdateProductAsync(int id, ProductRequestDto product)
        {
            await _productService.UpdateAsync(id, product);
        }
    }
}
