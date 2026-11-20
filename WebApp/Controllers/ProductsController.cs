using Microsoft.AspNetCore.Mvc;
using Service.Contract;
using Service.DTO;

namespace Giftingplatfrom.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        IProductsService _productsService;
        public ProductsController(IProductsService productsService)
        {
            _productsService = productsService;
        }

        [HttpPost("create-products")]
        public IActionResult CreateProducts(ProductDTO product)
        {
            var products = _productsService.AddProducts(product);
            return Ok(products);
        }


        [HttpGet("get-all-products")]
        public IActionResult GetAllProducts()
        {
            var products = _productsService.GetAllProducts();
            return Ok(products);
        }

        [HttpPost("update-products")]
        public IActionResult UpdateProducts(ProductDTO product)
        {
            var products = _productsService.UpdateProducts(product);
            return Ok(products);
        }

    }
}
