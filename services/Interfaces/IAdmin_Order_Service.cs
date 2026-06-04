using Core.Dtos.Admin;
using Core.Dtos.Common;
using Core.Params;
using Core.Result;

namespace Core.Interfaces
{
    public interface IAdmin_Order_Service
    {
        Task<Paginated_Result<Admin_Order_Response_Dto>> Get_All_Async(Admin_Order_Params @params);

        Task<Service_Result<Admin_Order_Response_Dto>> Get_By_Id_Async(int id);

        Task<Service_Result<Admin_Order_Response_Dto>> Update_Status_Async(
            int id, Admin_Order_Status_Update_Dto dto);
    }
}
