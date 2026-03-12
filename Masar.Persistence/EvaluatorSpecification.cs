using Masar.Domain.Contract;
using Masar.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Persistence
{
    public static class EvaluatorSpecification 
    {
        public static IQueryable<TEntity> CreateQuery<TEntity,TKey>(ISpecification<TEntity,TKey> spec , IQueryable<TEntity> entryPoint) where TEntity : BaseEntity<TKey>, new()
        {
            var query = entryPoint;
            if(spec is not null )
            {
                if(spec.IncludeExprssions is not null && spec.IncludeExprssions.Any())
                {
                    query = spec.IncludeExprssions.Aggregate(query,
                            (current, includeExpression) => current.Include(includeExpression));
                }
                if(spec.Criteria is not null)
                {
                    query = query.Where(spec.Criteria);
                }
            }
            return query;
        }
    }
}
