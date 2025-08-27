using BookingManagementSystem.Application.DTOs.Requests.ProductRequest;

namespace BookingManagementSystem.Application.Interfaces.Services.StockService
{
    public interface IStockService
    {
        public Task IncreaseStockAmountAsync(int id, int amount);
        public Task DecreaseStockAmountAsync(int id, int amount);
        public Task ChangeQuantityAsync(ProductStockRequestDto productStockRequestDto);
    }
}
