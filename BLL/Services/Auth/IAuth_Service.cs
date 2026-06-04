using Core.Dtos.Auth;
using Core.Result;

namespace BLL.Services.Auth
{
    public interface IAuth_Service
    {
        Task<Service_Result<Auth_Response_Dto>> Register_Pet_Owner_Async(Register_Pet_Owner_Dto dto);
        Task<Service_Result<Auth_Response_Dto>> Register_Doctor_Async(Register_Doctor_Dto dto);
        Task<Service_Result<Auth_Response_Dto>> Login_Async(Login_Dto dto);
    }
}
