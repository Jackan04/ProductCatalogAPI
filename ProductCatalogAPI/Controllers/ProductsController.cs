using Microsoft.AspNetCore.Mvc;
using ProductCatalogAPI.Dtos;
using ProductCatalogAPI.Services;

namespace ProductCatalogAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> Get([FromQuery] string? category)
        {
            var products = await _service.GetAllAsync(category);

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponseDto>> GetById(Guid id)
        {
            var product = await _service.GetByIdAsync(id);

            if (product is null)
            {
                return NotFound($"Product not found ({id})");
            }

            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<ProductResponseDto>> Create([FromBody] CreateProductDto dto)
        {
            var newProduct = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newProduct.Id },
                newProduct);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductResponseDto>> Update(Guid id, [FromBody] UpdateProductDto dto)
        {
            var updatedProduct = await _service.UpdateAsync(id, dto);

            if (updatedProduct is null) return NotFound($"Product not found ({id})");

            return Ok(updatedProduct);
        }

        [HttpPatch("{id}/stock")]
        public async Task<ActionResult> DecreaseStock(Guid id, [FromBody] int quantity)
        {
            var result = await _service.DecreaseStockAsync(id, quantity);

            switch (result)
            {
                case Enums.StockUpdateResult.Success:
                    return NoContent();
                case Enums.StockUpdateResult.NotFound:
                    return NotFound();
                case Enums.StockUpdateResult.InsufficientStock:
                    return Conflict("Insufficient stock available.");
                default:
                    return StatusCode(500);
            }
        }

        [HttpDelete("{id}")]

        public async Task<ActionResult> Delete(Guid id)
        {
            var success = await _service.DeleteAsync(id);

            if (!success) return NotFound($"Product not found ({id})");

            return NoContent();
        }
    }
}