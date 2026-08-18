using System.Collections.Generic;
using System.Threading.Tasks;
using Ecommerce.Shared.DTOs;

namespace E_Commerce.API.Interface
{
    public interface IClienteService
    {
        Task<(IEnumerable<ClienteReadDTO> Items, int Total)> GetPagedAsync(int page, int pageSize, string? busqueda);
        Task<ClienteReadDTO?> GetByIdAsync(int idCliente);
        Task<ClienteReadDTO> CreateAsync(ClienteCreateDTO dto);
        Task<bool> UpdateAsync(int idCliente, ClienteUpdateDTO dto);
        Task<bool> DeleteAsync(int idCliente);
    }
}