using BookingManagementSystem.Application.DTOs.Requests.ProductRequest;
using BookingManagementSystem.Application.DTOs.Responses;
using BookingManagementSystem.Application.Interfaces.Repositories;
using BookingManagementSystem.Application.Interfaces.Services.ProductService;
using BookingManagementSystem.Domain.Constants;
using BookingManagementSystem.Domain.Exceptions;
using BookingManagementSystem.Domain.Entities;

namespace BookingManagementSystem.Application.Services.ProductService
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task AddAsync(ProductRequestDto product)
        {
            var existingProduct = await _productRepository.GetProductByNameAsync(product.Name);

            if (existingProduct != null)
                throw new DomainValidationException("Bu isme ait ürün zaten mevcut", ErrorCodes.AlreadyExists);

            await _productRepository.AddAsync(new Product
            {
                Description = product.Description,
                DiscountedPrice = product.DiscountedPrice,
                Name = product.Name,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
            });
        }
        public async Task<ICollection<ProductResponseDto>> GetFilteredProductsAsync(ProductFilterRequestDto filter)
        {
            var products = await _productRepository.GetFilteredProductsAsync(filter);

            if (products.Count == 0)
                throw new DomainValidationException("Ürün bulunamadi", ErrorCodes.NotFound);

            return products.Select(x => new ProductResponseDto
            {
                Description = x.Description,
                DiscountedPrice = x.DiscountedPrice,
                Name = x.Name,
                Price= x.Price,
                ProductId = x.Id,
                StockQuantity = x.StockQuantity
            }).ToList();
        }
        public async Task<ProductResponseDto> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
                throw new DomainValidationException("Ürün bulunamadi", ErrorCodes.NotFound);

            return new ProductResponseDto
            {
                Description = product.Description,
                DiscountedPrice= product.DiscountedPrice,
                Name= product.Name,
                Price = product.Price,
                ProductId = product.Id,
                StockQuantity = product.StockQuantity,
            };
        }
        public async Task RemoveAsync(int id)
        {
            int affectedRows = await _productRepository.ExecuteDeleteAsync(id);

            if (affectedRows == 0)
                throw new DomainValidationException("Böyle bir ürün bulunamadi.", ErrorCodes.NotFound);
        }
        public async Task UpdateAsync(int id, ProductRequestDto product)
        {
            int affectedRows = await _productRepository.ExecuteUpdateAsync(id, product);

            if (affectedRows == 0)
                throw new DomainValidationException("Ürün bulunamadi.", ErrorCodes.NotFound);
        }
    }
}
