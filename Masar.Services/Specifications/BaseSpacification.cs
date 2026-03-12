using Masar.Domain.Contract;
using Masar.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Services.Specifications
{
    internal class BaseSpacification<TEntity, Key> : ISpecification<TEntity, Key> where TEntity : BaseEntity<Key>, new()
    {
        public ICollection<Expression<Func<TEntity, object>>> IncludeExprssions { get; } = [];
        public Expression<Func<TEntity, bool>> Criteria { get; } = default!;

        Expression<Func<TEntity, bool>> ISpecification<TEntity, Key>.Criteria { get; } = default!;
        public BaseSpacification(Expression<Func<TEntity, bool>> criteria)
        {
            Criteria = criteria;
        }
        protected void AddIncludeExp(Expression<Func<TEntity, object>> include)
        {
            IncludeExprssions.Add(include);
        }

    }
}
