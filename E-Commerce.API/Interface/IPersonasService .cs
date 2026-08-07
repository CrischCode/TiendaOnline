using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.Shared.DTOs;
using E_Commerce.API.Model;

namespace E_Commerce.API.Interfaces; 

public interface IPersonaService
{
    Task<(IEnumerable<PersonaReadDto> Items, int Total)> GetPagedAsync(int page, int pageSize, Guid? idPersona, string? busqueda);
    Task<PersonaReadDto?> GetByIdAsync(Guid id);
    Task<PersonaReadDto> CreateAsync(PersonaCreateDto dto);
    Task<bool> PatchAsync(Guid id, PersonaPatchDto dto);
    Task<bool> DeleteAsync(Guid id);
}