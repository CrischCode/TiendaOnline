using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using E_Commerce.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.API.Service;
using Ecommerce.Shared.DTOs;

namespace E_Commerce.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonaController : ControllerBase
    {
       private readonly IPersonaService _personaService;

       public PersonaController(IPersonaService personaService)
        {
            _personaService = personaService;
        }  

        [HttpGet]
        public async Task<IActionResult> GetPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] Guid? idPersona = null,
            [FromQuery] string? busqueda = null
        )
        {
            var (items, total) = await _personaService.GetPagedAsync(page, pageSize, idPersona, busqueda);
            return Ok(new {items, total});  
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var(items, total) = await _personaService.GetPagedAsync(1,1,id,null);
            var persona = items.FirstOrDefault();
            if(persona == null) return NotFound();
            return Ok(persona);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PersonaCreateDto dto)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);

            var crear = await _personaService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new {id = crear.IdPersona}, crear);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(Guid id, [FromBody] PersonaPatchDto dto)
        {
            var cambio = await _personaService.PatchAsync(id, dto);
            if(!cambio) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var delete = await _personaService.DeleteAsync(id);
            if(!delete) return NotFound();
            return NoContent();
        }


        
    }
}