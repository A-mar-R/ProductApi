using Application.DTOs.Products;
using Application.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<PagedResponse<ProductResponse>> GetAllAsync(
    PaginationRequest paginationRequest);

        Task<ProductResponse?> GetByIdAsync(int id);

        Task<ProductResponse> CreateAsync(
            CreateProductRequest request);

        Task<bool> UpdateAsync(
            int id,
            UpdateProductRequest request);

        Task<bool> DeleteAsync(int id);
    }
}
