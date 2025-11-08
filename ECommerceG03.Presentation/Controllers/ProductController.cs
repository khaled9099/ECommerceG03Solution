using Microsoft.AspNetCore.Mvc;
using ECommerceG03.Services;
using ECommerceG03.Services.Dtos;

namespace ECommerceG03.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IServicesManager _servicesManager;

        public ProductController(IServicesManager servicesManager)
        {
            _servicesManager = servicesManager;
        }

        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
        {
            var types = await _servicesManager.ProductServices.GetAllTypes();
            return Ok(types);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await _servicesManager.ProductServices.GetProductById(id);
            if (product == null) return NotFound();
            return Ok(product);
        }
    }
}
