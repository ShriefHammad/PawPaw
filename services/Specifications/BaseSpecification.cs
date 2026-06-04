using System.Linq.Expressions;

namespace Core.Specifications
{
    public abstract class BaseSpecification<T> : ISpecification<T>
    {
        public Expression<Func<T, bool>>? Criteria { get; private set; }

        public List<Expression<Func<T, object>>> Includes { get; } = new();

        public Expression<Func<T, object>>? OrderBy { get; private set; }
        public Expression<Func<T, object>>? OrderByDesc { get; private set; }

        public int Skip { get; private set; }
        public int Take { get; private set; }
        public bool Is_Pagination_Enabled { get; private set; }

        protected BaseSpecification() { }

        protected BaseSpecification(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        }

        protected void Add_Include(Expression<Func<T, object>> includeExpression)
            => Includes.Add(includeExpression);

        protected void Add_OrderBy(Expression<Func<T, object>> orderByExpression)
            => OrderBy = orderByExpression;

        protected void Add_OrderByDesc(Expression<Func<T, object>> orderByDescExpression)
            => OrderByDesc = orderByDescExpression;

        protected void Apply_Pagination(int skip, int take)
        {
            Skip = skip;
            Take = take;
            Is_Pagination_Enabled = true;
        }
    }
}
