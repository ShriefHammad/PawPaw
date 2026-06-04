using Core.Specifications;

namespace Core.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> Get_By_Id_Async(int id);

        Task<IReadOnlyList<T>> Get_All_Async();

        Task<T?> Get_By_Id_With_Spec_Async(ISpecification<T> spec);

        Task<IReadOnlyList<T>> Get_All_With_Spec_Async(ISpecification<T> spec);

        Task<int> Count_Async(ISpecification<T> spec);

        Task Add_Async(T entity);

        void Update(T entity);

        void Delete(T entity);
    }
}
