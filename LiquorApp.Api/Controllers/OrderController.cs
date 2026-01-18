using Microsoft.AspNetCore.Mvc;
using LiquorApp.Domain.Entities;
using LiquorApp.Application.Interfaces;
using LiquorApp.Application.DTOs;
using AutoMapper;

namespace LiquorApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrderController(IOrderService orderService, IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
        {
            var entities = await _orderService.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<OrderDto>>(entities));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(int id)
        {
            var entity = await _orderService.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<OrderDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> PostOrder([FromBody] OrderDto dto)
        {
            var entity = _mapper.Map<Order>(dto);
            await _orderService.CreateAsync(entity);
            return CreatedAtAction(nameof(GetOrder), new { id = entity.Id }, _mapper.Map<OrderDto>(entity));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, [FromBody] OrderDto dto)
        {
            var existing = await _orderService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<Order>(dto);
            entity.Id = id;
            await _orderService.UpdateAsync(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var existing = await _orderService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _orderService.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> Search(string term)
        {
            var entities = await _orderService.SearchAsync(term);
            return Ok(_mapper.Map<IEnumerable<OrderDto>>(entities));
        }
    }
}
