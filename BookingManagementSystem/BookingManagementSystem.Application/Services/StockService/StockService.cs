using BookingManagementSystem.Application.DTOs.Requests.ProductRequest;
using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Domain.Constants;
using BookingManagementSystem.Domain.Exceptions;
using BookingManagementSystem.Domain.Enums;
using BookingManagementSystem.Application.Interfaces.Services.StockService;

namespace BookingManagementSystem.Application.Services.StockService
{
    public class StockService : IStockService
    {
        private readonly IProductRepository _productRepository;
        public StockService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task IncreaseStockAmountAsync(int id, int amount)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                throw new DomainValidationException("Ürün bulunamadi", ErrorCodes.NotFound);

            product.StockQuantity = product.StockQuantity + amount;

            _productRepository.UpdateProduct(id, product);
        }
        public async Task DecreaseStockAmountAsync(int id, int amount)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                throw new DomainValidationException("Ürün bulunamadi", ErrorCodes.NotFound);

            if (product.StockQuantity < amount)
                throw new DomainValidationException("Sistemde bu miktarda ürün bulunmamaktadır", ErrorCodes.StockOutOfRange);

            product.StockQuantity = product.StockQuantity - amount;

            _productRepository.UpdateProduct(id, product);
        }
        public async Task ChangeQuantityAsync(ProductStockRequestDto productStockRequestDto)
        {
            // try
            // BeginTransaction
            if (productStockRequestDto.AmountType == StockChangeType.Booking)
            {
                // BookingService.AddProduct();
                // IncreaseStockAmountAsync();
                // DecreaseStockAmountAsync();
            }
            else if (productStockRequestDto.AmountType == StockChangeType.Sale)
            {
                // SalesService.SaleProduct();
                // IncreaseStockAmountAsync();
                // DecreaseStockAmountAsync();
            }
            else if (productStockRequestDto.AmountType == StockChangeType.Purchase)
            {
                // PurchaseService.PurchaseProduct();
                // IncreaseStockAmountAsync();
                // DecreaseStockAmountAsync();
            }
            // catch
            // rollback transaction
        }
    }
}
