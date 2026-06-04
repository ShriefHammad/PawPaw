using Core.Dtos.Common;
using Core.Dtos.Doctors;
using Core.Params;
using Core.Result;

namespace Core.Interfaces
{
    public interface IDoctorService
    {
        Task<Paginated_Result<Doctor_Response_Dto>> Get_All_Async(Doctor_Params doctorParams);

        Task<Service_Result<Doctor_Response_Dto>> Get_By_Id_Async(string id);

        Task<Service_Result<Doctor_Response_Dto>> Create_Async(Doctor_Create_Dto dto);

        Task<Service_Result<Doctor_Response_Dto>> Update_Async(string id, Doctor_Update_Dto dto);

        Task<Service_Result<bool>> Delete_Async(string id);

        Task<Service_Result<Doctor_Response_Dto>> Get_My_ProfileAsync(string currentUserId);
        // Admin variant: includes/excludes soft-deleted based on flag.
        Task<Paginated_Result<Doctor_Response_Dto>> Get_All_For_Admin_Async(Admin_Doctor_Params @params);
    }
}
