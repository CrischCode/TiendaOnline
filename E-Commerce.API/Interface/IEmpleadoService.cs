using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce.Shared.DTOs;

namespace E_Commerce.API.Interface
{
    public interface IEmpleadoService
    {
        Task<(IEnumerable<EmpleadoReadDTO> Items, int Total)> GetPagedAsync(int page, int pageSize, string? busqueda);
        Task<EmpleadoReadDTO?> GetByIdAsync(int idEmpleado);
        Task<EmpleadoReadDTO> CreateAsync(EmpleadoCreateDTO dto);
        Task<bool> UpdateAsync(int idEmpleado, EmpleadoUpdateDTO dto);
        Task<bool> DeleteAsync(int idEmpleado);
    }
}