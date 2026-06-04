using Core.Dtos.Admin;
using Core.Dtos.Common;
using Core.Params;
using Core.Result;

namespace Core.Interfaces
{
    public interface IAdmin_User_Service
    {
        Task<Paginated_Result<Admin_User_Response_Dto>> Get_All_Async(Admin_User_Params @params);

        Task<Service_Result<Admin_User_Response_Dto>> Get_By_Id_Async(string id);

        Task<Service_Result<Admin_User_Response_Dto>> Update_Async(string id, Admin_User_Update_Dto dto);

        Task<Service_Result<bool>> Delete_Async(string id, string acting_admin_id);

        Task<Service_Result<bool>> Ban_Async(string id, string acting_admin_id);

        Task<Service_Result<bool>> Unban_Async(string id);

        Task<Service_Result<Admin_User_Response_Dto>> Change_Role_Async(
            string id, Admin_User_Role_Update_Dto dto, string acting_admin_id);
    }
}
