using Masar.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Masar.Domain.Contract
{
    public interface ISpecification<TEntity,Key> where TEntity: BaseEntity<Key>, new()
    {
        public ICollection<Expression<Func<TEntity,object>>> IncludeExprssions { get; }
        public Expression<Func<TEntity, bool>> Criteria { get; }
    }
}
