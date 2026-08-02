using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Persistence
{
    public static class EvaluatorSpecification
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(ISpecification<TEntity, TKey> spec, IQueryable<TEntity> entryPoint) where TEntity : BaseEntity<TKey>, new()
        {
            var query = entryPoint;
            if (spec is not null)
            {
                if (spec.Criteria is not null)
                    query = query.Where(spec.Criteria);

                if (spec.OrderByAsc is not null)
                    query = query.OrderBy(spec.OrderByAsc);

                if (spec.OrderByDesc is not null)
                    query = query.OrderByDescending(spec.OrderByDesc);

                if (spec.IncludeExprssions is not null && spec.IncludeExprssions.Any())
                    query = spec.IncludeExprssions.Aggregate(query,
                            (current, includeExpression) => current.Include(includeExpression));

                if (spec.IncludeStrings is not null && spec.IncludeStrings.Any())
                    query = spec.IncludeStrings.Aggregate(query,
                            (current, includeString) => current.Include(includeString));

                if (spec.IsPaginated)
                {
                    query = query.Skip(spec.Skip).Take(spec.Take);
                }

            }
            return query;
        }
    }
}