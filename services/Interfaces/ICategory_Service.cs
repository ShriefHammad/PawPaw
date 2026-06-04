using Core.Dtos.Marketplace;
using Core.Result;

namespace Core.Interfaces
{
    public interface ICategory_Service
    {
        Task<Service_Result<IReadOnlyList<Category_Response_Dto>>> Get_All_Async();
        Task<Service_Result<Category_Response_Dto>> Get_By_Id_Async(int id);
    }
}
