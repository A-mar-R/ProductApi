using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
namespace Application.Interfaces
{
    public  interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
    }
}
