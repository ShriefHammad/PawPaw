using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Dtos.StrayPets;
using Core.Result;

namespace Core.Interfaces
{
    public interface IStrayPet_Service
    {
        Task<Service_Result<StrayPet_Response_Dto>> Create_Async(Create_StrayPet_Dto dto, string currentUserId);
        Task<Service_Result<IReadOnlyList<StrayPet_Response_Dto>>> Get_Nearby_Async(double lat, double lng, double radiusInKm, string? statusFilter);
        Task<Service_Result<StrayPet_Response_Dto>> Update_Status_Async(int id, Update_StrayPet_Status_Dto dto, string currentUserId);
    }
}   