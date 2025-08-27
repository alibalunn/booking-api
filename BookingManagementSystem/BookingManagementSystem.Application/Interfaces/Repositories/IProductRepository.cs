using BookingManagementSystem.Application.DTOs.Requests.ProductRequest;
using BookingManagementSystem.Domain.Entities;

namespace BookingManagementSystem.Application.Interfaces.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        public Task<Product?> GetProductByNameAsync(string name);
        public Task<ICollection<Product>> GetFilteredProductsAsync(ProductFilterRequestDto employeeFilter);
        public Task<int> ExecuteUpdateAsync(int id, ProductRequestDto product);
        public void UpdateProduct(int id, Product product);
    }
}
