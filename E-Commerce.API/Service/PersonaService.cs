using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using E_Commerce.API.Data;
using E_Commerce.API.Interfaces;
using E_Commerce.API.Model;
using Ecommerce.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.API.Service
{
    public class PersonaService : IPersonaService
    {
        private readonly ApplicationDbContext _context;

        public PersonaService(ApplicationDbContext contex)
        {
            _context = contex;
        }

        public async Task<(IEnumerable<PersonaReadDto> Items, int Total)> GetPagedAsync(int page, int pageSize, Guid? idPersona, string? busqueda)
        {
            var query = _context.Personas.AsQueryable();

            //filltro por id
            if (idPersona.HasValue)
            {
                query = query.Where(p => p.IdPersona == idPersona.Value);
            }

            //filtro por nombre o apellido
            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                query = query.Where(p =>
                    p.PrimerNombre.Contains(busqueda) ||
                    p.PrimerApellido.Contains(busqueda) ||
                    (p.Telefono != null && p.Telefono.Contains(busqueda))
                );
            }

            int total = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PersonaReadDto
                {
                    PrimerNombre = p.PrimerNombre,
                    SegundoNombre = p.SegundoNombre,
                    PrimerApellido = p.PrimerApellido,
                    SegundoApellido = p.SegundoApellido,
                    Telefono = p.Telefono,
                    FechaNacimiento = p.FechaNacimiento,
                    FechaRegistro = p.FechaRegistro,
                    Activo = p.Activo
                })
                .ToListAsync();

            return (items, total);
        }
        public async Task<PersonaReadDto> CreateAsync(PersonaCreateDto dto)
        {
            var persona = new Persona
            {
                PrimerNombre = dto.PrimerApellido,
                SegundoNombre = dto.SegundoNombre,
                PrimerApellido = dto.PrimerApellido,
                SegundoApellido = dto.SegundoApellido,
                Telefono = dto.Telefono,
                FechaNacimiento = dto.FechaNacimiento,
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            };

            _context.Personas.Add(persona);

            return new PersonaReadDto
            {
                PrimerNombre = dto.PrimerApellido,
                SegundoNombre = dto.SegundoNombre,
                PrimerApellido = dto.PrimerApellido,
                SegundoApellido = dto.SegundoApellido,
                Telefono = dto.Telefono,
                FechaNacimiento = dto.FechaNacimiento,
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            };
        }

        public async Task<bool> PatchAsync(Guid id, PersonaUpdateDto dto)
        {
            var persona = await _context.Personas.FindAsync(id);
            if(persona == null) return false;

            if (dto.PrimerNombre != null) persona.PrimerNombre = dto.PrimerNombre;
            if (dto.SegundoNombre != null) persona.SegundoNombre = dto.SegundoNombre;
            if (dto.PrimerApellido != null) persona.PrimerApellido = dto.PrimerApellido;
            if (dto.SegundoApellido != null) persona.SegundoApellido = dto.SegundoApellido;
            if (dto.Telefono != null) persona.Telefono = dto.Telefono;
            if (dto.FechaNacimiento.HasValue) persona.FechaNacimiento = dto.FechaNacimiento.Value;
            if (dto.Activo != persona.Activo) persona.Activo = dto.Activo;
            _context.Personas.Update(persona);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var persona = await _context.Personas.FindAsync(id);
            if(persona == null) return false;

            _context.Personas.Remove(persona);
            if(persona == null) return true;
            return await _context.SaveChangesAsync() > 0;
        }
    }
}