using Microsoft.AspNetCore.Mvc;
using LiquorApp.Domain.Entities;
using LiquorApp.Application.Interfaces;
using LiquorApp.Application.DTOs;
using AutoMapper;

namespace LiquorApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IMapper _mapper;

        public CustomerController(ICustomerService customerService, IMapper mapper)
        {
            _customerService = customerService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomers()
        {
            var entities = await _customerService.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<CustomerDto>>(entities));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetCustomer(int id)
        {
            var entity = await _customerService.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<CustomerDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Post([FromBody] CustomerDto dto)
        {
            var entity = _mapper.Map<Customer>(dto);
            await _customerService.CreateAsync(entity);
            return CreatedAtAction(nameof(GetCustomer), new { id = entity.Id }, _mapper.Map<CustomerDto>(entity));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CustomerDto dto)
        {
            var existing = await _customerService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<Customer>(dto);
            entity.Id = id;
            await _customerService.UpdateAsync(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _customerService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _customerService.DeleteAsync(id);
            return NoContent();
        }
    }
}
