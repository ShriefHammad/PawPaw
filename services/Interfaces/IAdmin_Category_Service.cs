using Core.Dtos.Admin;
using Core.Dtos.Marketplace;
using Core.Result;

namespace Core.Interfaces
{
    public interface IAdmin_Category_Service
    {
        Task<Service_Result<IReadOnlyList<Category_Response_Dto>>> Get_All_Async(bool include_deleted);

        Task<Service_Result<Category_Response_Dto>> Create_Async(Category_Create_Dto dto);

        Task<Service_Result<Category_Response_Dto>> Update_Async(int id, Category_Update_Dto dto);

        Task<Service_Result<bool>> Delete_Async(int id);
    }
}
