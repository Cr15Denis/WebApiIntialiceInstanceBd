using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiIntialiceInstanceBd.IServices;
using WebApiIntialiceInstanceBd.Models;

namespace WebApiIntialiceInstanceBd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }


        ///api/product
        [HttpGet]
        public async Task<ActionResult<List<Product>>> GetProducts()
        {
            var productos = await _productService.ReadProductsAsync();
            return Ok(productos);
        }

    }
}
