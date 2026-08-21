using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using E_Commerce.API.Data;
using E_Commerce.API.Interface;
using E_Commerce.API.Model;
using Ecommerce.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.API.Service
{
    public class EmpleadoService: IEmpleadoService
    {
        private readonly ApplicationDbContext _context;

        public EmpleadoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<EmpleadoReadDTO> Items, int Total)> GetPagedAsync(int page, int pageSize, string? busqueda)
        {
            page  = page < 1 ? 1: page;
            pageSize = pageSize < 1 ? 10: (pageSize > 100 ? 100: pageSize);

            var query = _context.Empleados
                .Include(c => c.Persona)
                .AsQueryable();
            
            if(!string.IsNullOrWhiteSpace(busqueda))
            {
                query = query.Where(c => 
                    c.Persona.PrimerNombre.Contains(busqueda) ||
                    c.Persona.PrimerApellido.Contains(busqueda) ||
                    (c.Persona.Telefono != null && c.Persona.Telefono.Contains(busqueda))
                );
            }
            int total = await query.CountAsync();

            var items = await query 
                .Skip((page-1)*pageSize)
                .Take(pageSize)
                .Select(c => new EmpleadoReadDTO
                {   
                    IdEmpleado = c.IdEmpleado,
                    IdPersona = c.IdPersona,
                    PrimerNombre = c.Persona.PrimerNombre,
                    SegundoNombre = c.Persona.SegundoNombre,
                    PrimerApellido = c.Persona.PrimerApellido,
                    SegundoApellido = c.Persona.SegundoApellido,
                    Telefono = c.Persona.Telefono,
                    Activo = c.Persona.Activo
                })
                .ToListAsync();

                return (items, total);
        }

        public async Task<EmpleadoReadDTO?> GetByIdAsync(int idEmpleado)
        {
            return await _context.Empleados
                .Include(c => c.Persona)
                .Where(c => c.IdEmpleado == idEmpleado)
                .Select(c => new EmpleadoReadDTO
                {
                    IdEmpleado = c.IdEmpleado,
                    IdPersona = c.IdPersona,
                    PrimerNombre = c.Persona.PrimerNombre,
                    SegundoNombre = c.Persona.SegundoNombre,
                    PrimerApellido = c.Persona.PrimerApellido,
                    SegundoApellido = c.Persona.SegundoApellido,
                    Telefono = c.Persona.Telefono,
                    Activo = c.Persona.Activo
                })
                .FirstOrDefaultAsync();
        }

        public async  Task<EmpleadoReadDTO> CreateAsync(EmpleadoCreateDTO dto)
        {
            using var transaction = _context.Database.BeginTransaction();
            try {
            var existePersona = await _context.Personas.AnyAsync(c => c.IdPersona == dto.IdPersona);
            var existeEmpleado = await _context.Empleados.AnyAsync(e => e.IdPersona ==dto.IdPersona);
                
            if(!existePersona)
            {
                throw new Exception("La persona no exite");
            }

            if(existeEmpleado == true)
            {
                throw new Exception("El empleado ya existe");
            }

            var empleado = new Empleado
            {
              IdPersona = dto.IdPersona,
              FechaIngreso = DateTime.UtcNow,
            };

            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return await GetByIdAsync(empleado.IdEmpleado) ?? throw new Exception("Error al crear empleado.");
            
            } 
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int idEmpleado, EmpleadoUpdateDTO dto)
        {
            var updateEmpleado = await _context.Empleados.FindAsync(idEmpleado);

            if(updateEmpleado == null) return false;

            updateEmpleado.Activo = dto.Activo;
            
            _context.Empleados.Update(updateEmpleado);
            return await _context.SaveChangesAsync() > 0;
        }
        
        public async Task<bool> DeleteAsync(int idEmpleado)
        {
            var deleteEmpleado = await _context.Empleados.FindAsync(idEmpleado);
            if(deleteEmpleado == null) return false;

            _context.Empleados.Remove(deleteEmpleado);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}