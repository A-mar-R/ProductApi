using Application.DTOs.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IItemService
    {
        Task<IReadOnlyList<ItemResponse>> GetAllAsync();

        Task<ItemResponse?> GetByIdAsync(int id);

        Task<ItemResponse> CreateAsync(CreateItemRequest request);

        Task<bool> UpdateAsync(int id, UpdateItemRequest request);

        Task<bool> DeleteAsync(int id);
    }
}
