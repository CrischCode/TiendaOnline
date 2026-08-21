using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using E_Commerce.API.Interface;
using Ecommerce.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadoController : ControllerBase
    {
        private readonly IEmpleadoService _empleadoService;

        public EmpleadoController(IEmpleadoService empleadoService)
        {
            _empleadoService = empleadoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? busqueda = null)
        {
            var (items, total) = await _empleadoService.GetPagedAsync(page, pageSize, busqueda);
            return Ok(new {items, total});
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmpleadoCreateDTO dto)
        {
            try
            {
               var empleadoNuevo = await _empleadoService.CreateAsync(dto);
               return Ok(empleadoNuevo); 
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmpleadoUpdateDTO dto)
        {
            var result = await _empleadoService.UpdateAsync(id, dto);
            if(!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var delete = await _empleadoService.DeleteAsync(id);
            if(!delete) return NotFound();
            return NoContent();
        }
    }
}