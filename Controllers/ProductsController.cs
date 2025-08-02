using Microsoft.AspNetCore.Mvc;
using ProductCrud.Application.Contracts;
using ProductCrud.Application.Dto;

namespace ProductCrud.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productsService;
        public ProductsController(IProductService service) => _productsService = service;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _productsService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var product = await _productsService.GetByIdAsync(id);
            return product == null ? NotFound() : Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ProductDto dto)
        {
            await _productsService.AddAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ProductDto dto)
        {
            if (id != dto.Id) return BadRequest();
            await _productsService.UpdateAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productsService.DeleteAsync(id);
            return NoContent();
        }
    }
}
