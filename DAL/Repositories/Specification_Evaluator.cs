using Core.Specifications;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    internal static class Specification_Evaluator<T> where T : class
    {
        public static IQueryable<T> Get_Query(IQueryable<T> inputQuery, ISpecification<T> spec)
        {
            var query = inputQuery;

            if (spec.Criteria is not null)
                query = query.Where(spec.Criteria);

            if (spec.OrderBy is not null)
                query = query.OrderBy(spec.OrderBy);
            else if (spec.OrderByDesc is not null)
                query = query.OrderByDescending(spec.OrderByDesc);

            query = spec.Includes.Aggregate(query,
                (currentQuery, includeExpression) => currentQuery.Include(includeExpression));

            if (spec.Is_Pagination_Enabled)
                query = query.Skip(spec.Skip).Take(spec.Take);

            return query;
        }
    }
}
