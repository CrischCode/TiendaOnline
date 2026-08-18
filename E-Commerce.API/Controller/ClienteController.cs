using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.API.Interface;
using Ecommerce.Shared.DTOs;

namespace E_Commerce.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClienteController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? busqueda = null)
        {
            var (items, total) = await _clienteService.GetPagedAsync(page, pageSize, busqueda);
            return Ok(new { items, total });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClienteCreateDTO dto)
        {
            try
            {
                var clienteNuevo = await _clienteService.CreateAsync(dto);
                return Ok(clienteNuevo);
            } 
            catch(Exception ex)
            {
               return BadRequest(ex.Message); 
            } 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ClienteUpdateDTO dto)
        {
            var result = await _clienteService.UpdateAsync(id, dto);
            if(!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var delete = await _clienteService.DeleteAsync(id);
            if(!delete) return NotFound();
            return NoContent();
        }
    }
}