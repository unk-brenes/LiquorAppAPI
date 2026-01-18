using Microsoft.AspNetCore.Mvc;
using LiquorApp.Domain.Entities;
using LiquorApp.Application.Interfaces;
using LiquorApp.Application.DTOs;
using AutoMapper;

namespace LiquorApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public InventoryController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var entities = await _productService.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<ProductDto>>(entities));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var entity = await _productService.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<ProductDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult<ProductDto>> Post([FromBody] ProductDto dto)
        {
            var entity = _mapper.Map<Product>(dto);
            await _productService.CreateAsync(entity);
            return CreatedAtAction(nameof(GetProduct), new { id = entity.Id }, _mapper.Map<ProductDto>(entity));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ProductDto dto)
        {
            var existing = await _productService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<Product>(dto);
            entity.Id = id;
            await _productService.UpdateAsync(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _productService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _productService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> Search(string term)
        {
            var entities = await _productService.SearchAsync(term);
            return Ok(_mapper.Map<IEnumerable<ProductDto>>(entities));
        }
    }
}
