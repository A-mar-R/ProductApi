using Application.Pagination;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);

        Task<PagedResponse<Product>> GetAllAsync(PaginationRequest paginationRequest);

        Task AddAsync(Product product);

        void Update(Product product);

        void Delete(Product product);
    }
}
