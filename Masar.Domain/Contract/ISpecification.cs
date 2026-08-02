using Masar.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Contract
{
    public interface ISpecification<TEntity, Key> where TEntity : BaseEntity<Key>, new()
    {
        public ICollection<Expression<Func<TEntity, object>>> IncludeExprssions { get; }

        public List<string> IncludeStrings { get; }

        public Expression<Func<TEntity, bool>> Criteria { get; }
        public Expression<Func<TEntity, object>> OrderByAsc { get; }
        public Expression<Func<TEntity, object>> OrderByDesc { get; }

        public int Take { get; }
        public int Skip { get; }
        public bool IsPaginated { get; }


    }
}