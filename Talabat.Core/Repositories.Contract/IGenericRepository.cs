using System;
using Talabat.Core.Entity;
using Talabat.Core.Specifications;

namespace Talabat.Core.Repositories.Contract
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();

        Task<IEnumerable<T>> GetAllWithSpec (ISpecification<T> specification);
        Task<T?> GetWithSpec (ISpecification<T> specification);


    }
}
