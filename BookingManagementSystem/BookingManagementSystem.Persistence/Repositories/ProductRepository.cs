using BookingManagementSystem.Application.DTOs.Requests.ProductRequest;
using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Application.Services.Filters;
using BookingManagementSystem.Domain.Entities;
using BookingManagementSystem.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace BookingManagementSystem.Persistence.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(BookingDbContext context) : base(context)
        {
        }

        public async Task<int> ExecuteUpdateAsync(int id, ProductRequestDto product)
        {
            return await Table
                .Where(p => p.Id == id)
                .ExecuteUpdateAsync(p => p
                    .SetProperty(p => p.Price, product.Price)
                    .SetProperty(p => p.DiscountedPrice, product.DiscountedPrice)
                    .SetProperty(p => p.Description, product.Description)
                    .SetProperty(p => p.Name, product.Name)
                    .SetProperty(p => p.StockQuantity, product.StockQuantity));
        }
        public void UpdateProduct(int id, Product product)
        {
            Table.Update(product);
        }
        public async Task<ICollection<Product>> GetFilteredProductsAsync(ProductFilterRequestDto employeeFilter)
        {
            var query = GetFilteredProductsAsQuaryable(e =>
            {
                e
                .SetProperty(e => e.Name)
                .Contains(employeeFilter.Name)
                .WithPagination(employeeFilter.PageNumber, employeeFilter.PageSize);
            });

            if (employeeFilter.MinPrice != null && employeeFilter.MaxPrice != null)
            {
                query = query.Where(e => e.DiscountedPrice >= employeeFilter.MinPrice && e.DiscountedPrice <= employeeFilter.MaxPrice);
            }
            else if(employeeFilter.MaxPrice != null || employeeFilter.MinPrice != null)
            {
                if (employeeFilter.MaxPrice == null)
                    query = query.Where(e => e.DiscountedPrice >= employeeFilter.MinPrice);

                if (employeeFilter.MinPrice == null)
                    query = query.Where(e => e.DiscountedPrice <= employeeFilter.MaxPrice);
            }

            return await query.ToListAsync();
        }
        public async Task<Product?> GetProductByNameAsync(string name)
        {
            return await Table
                .FirstOrDefaultAsync(p => p.Name == name);
        }
        private IQueryable<Product> GetFilteredProductsAsQuaryable(Action<FilterBuilder<Product>> buildFilter)
        {
            var builder = new FilterBuilder<Product>(Table);

            buildFilter(builder);
            return builder.Build();
        }
    }
}
