using System;
using Microsoft.EntityFrameworkCore;
using Talabat.Core.Entity;
using Talabat.Core.Specifications;

namespace Talabat.Repository
{
    public static class SpecificationElevator<TEntity> where TEntity : BaseEntity 
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> query, ISpecification<TEntity> specification)
        {
            if (specification.Criteria != null)
                query = query.Where(specification.Criteria);

            if (specification.Includes != null)
                query = specification.Includes.Aggregate(query, (current, include) => current.Include(include));

            return query;
        }

    }
}
