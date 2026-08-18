using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using E_Commerce.API.Data;
using E_Commerce.API.Interface;
using E_Commerce.API.Model;
using Ecommerce.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.API.Service
{
    public class ClienteService : IClienteService
    {
        private readonly ApplicationDbContext _context;

        public ClienteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<ClienteReadDTO> Items, int Total)> GetPagedAsync(int page, int pageSize, string? busqueda)
        {
            page = page < 1 ? 1: page;
            pageSize = pageSize < 1 ? 10 : (pageSize > 100 ? 100 : pageSize);
            
            var query = _context.Clientes
                .Include(c => c.Persona)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                query = query.Where(c =>
                    c.Persona.PrimerNombre.Contains(busqueda) ||
                    c.Persona.PrimerApellido.Contains(busqueda) ||
                    (c.Persona.Telefono != null && c.Persona.Telefono.Contains(busqueda))
                );
            }

            int total = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new ClienteReadDTO
                {
                    IdCliente = c.IdCliente,
                    IdPersona = c.IdPersona,
                    FechaAlta = c.FechaAlta,
                    Puntos = c.Puntos,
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

        public async Task<ClienteReadDTO?> GetByIdAsync(int idCliente)
        {
            return await _context.Clientes
                .Include(c => c.Persona)
                .Where(c => c.IdCliente == idCliente)
                .Select(c => new ClienteReadDTO
                {
                    IdCliente = c.IdCliente,
                    IdPersona = c.IdPersona,
                    FechaAlta = c.FechaAlta,
                    Puntos = c.Puntos,
                    PrimerNombre = c.Persona.PrimerNombre,
                    SegundoNombre = c.Persona.SegundoNombre,
                    PrimerApellido = c.Persona.PrimerApellido,
                    SegundoApellido = c.Persona.SegundoApellido,
                    Telefono = c.Persona.Telefono,
                    Activo = c.Persona.Activo
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ClienteReadDTO> CreateAsync(ClienteCreateDTO dto)
        {   
            var existePersona = await _context.Personas.AnyAsync(p => p.IdPersona == dto.IdPersona);
            if(!existePersona)
            {
                throw new Exception("La persona no exite");
            }

            var clienteExiste = await _context.Clientes.AnyAsync(c => c.IdPersona == dto.IdPersona);
            if(clienteExiste == true)
            {
                throw new Exception("Esta persona ya esta registrada como un cliente");
            }
            var cliente = new Cliente
            {
                IdPersona = dto.IdPersona,
                FechaAlta = DateTime.UtcNow,
                Puntos = dto.Puntos
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            
            return await GetByIdAsync(cliente.IdCliente) ?? throw new Exception("Error al crear cliente.");
        }

        public async Task<bool> UpdateAsync(int idCliente, ClienteUpdateDTO dto)
        {
            var cliente = await _context.Clientes.FindAsync(idCliente);
            if(cliente == null) return false;

            cliente.Puntos = dto.Puntos; 

            _context.Clientes.Update(cliente);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int idCliente)
        {
            var cliente = await _context.Clientes.FindAsync(idCliente);
            if(cliente == null) return false;

            _context.Clientes.Remove(cliente);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}