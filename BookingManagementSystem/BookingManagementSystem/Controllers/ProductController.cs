using BookingManagementSystem.Application.DTOs.Requests.ProductRequest;
using BookingManagementSystem.Application.Interfaces.Managers;
using Microsoft.AspNetCore.Mvc;

namespace BookingManagementSystem.WebApi.Controllers
{
    [Route("products")]
    public class ProductController : Controller
    {
        private readonly IProductManager _productManager;
        public ProductController(IProductManager productManager)
        {
            _productManager = productManager;
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody]ProductRequestDto product)
        {
            await _productManager.AddProductAsync(product);

            return Ok(new
            {
                Product = product,
                Message = "Ürün başarılı şekilde eklendi."
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetFilteredProducts([FromQuery]ProductFilterRequestDto productFilter)
        {
            var products = await _productManager.GetFilteredProductsAsync(productFilter);

            return Ok(new
            {
                Products = products,
                Message = "Ürünler başarılı şekilde getirildi."
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProduct([FromRoute]int id)
        {
            var product = await _productManager.GetProductByIdAsync(id);

            return Ok(new
            {
                Product = product,
                Message = "Ürün başarılı şekilde getirildi."
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct([FromRoute]int id, [FromBody]ProductRequestDto product)
        {
            await _productManager.UpdateProductAsync(id, product);

            return Ok(new
            {
                Product = product,
                Message = "Ürün başarılı şekilde güncellendi."
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> RemoveAsync([FromRoute]int id)
        {
            await _productManager.RemoveProductAsync(id);

            return Ok(new
            {
                Id = id,
                Message = "Başarılı şekilde silindi."
            });
        }

        [HttpPost("{id:int}/increase-stock")] // ProductService (ProductRepository) -> IncreaseStock, DecreaseStock
        public async Task<IActionResult> IncreaseProductStock([FromRoute]int id, [FromBody]ProductStockRequestDto stockRequestDto)
        {
            await _productManager.IncreaseProductQuantity(id, stockRequestDto.Quantity);
            
            return Ok(new
            {
                Id = id,
                Message = "Stock başarılı şekilde arttırıldı"
            });
        }

        [HttpPost("{id:int}/decrease-stock")]
        public async Task<IActionResult> DecreaseProductStock([FromRoute]int id, [FromBody]ProductStockRequestDto stockRequestDto) // it will remove stockRequestDto.Type from here. We will send from the manager class
        { // for example we should send booking type from BookingManager or sale type from the SaleManager, it wond't come as parameter to controller.
            await _productManager.DecreaseProductQuantity(id, stockRequestDto.Quantity);

            return Ok(new
            {
                Id = id,
                Message = "Stock başarılı şekilde azaltıldı"
            });
        }
    }
}
