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
    public class BaseSpacification<TEntity, Key> : ISpecification<TEntity, Key> where TEntity : BaseEntity<Key>, new()
    {
        public ICollection<Expression<Func<TEntity, object>>> IncludeExprssions { get; } = [];

        public List<string> IncludeStrings { get; } = new List<string>();

        public Expression<Func<TEntity, bool>> Criteria { get; } = default!;

        public Expression<Func<TEntity, object>> OrderByAsc { get; private set; }
        public Expression<Func<TEntity, object>> OrderByDesc { get; private set; }

        public BaseSpacification(Expression<Func<TEntity, bool>> criteria)
        {
            Criteria = criteria;
        }

        protected void AddIncludeExp(Expression<Func<TEntity, object>> include)
        {
            IncludeExprssions.Add(include);
        }

        protected void AddIncludeString(string includeString)
        {
            IncludeStrings.Add(includeString);
        }

        protected void AddOrderByAsc(Expression<Func<TEntity, object>> orderByAsc)
        {
            OrderByAsc = orderByAsc;
        }


        protected void AddOrderByDesc(Expression<Func<TEntity, object>> orderByDesc)
        {
            OrderByDesc = orderByDesc;
        }


        public int Take { get; private set; }
        public int Skip { get; private set; }
        public bool IsPaginated { get; private set; }

        protected void AppyPaginations(int pageSize,int pageIndex)
        {
            IsPaginated = true;
            Take = pageSize;
            Skip = (pageIndex - 1) * pageSize;
        }

    }
}