using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Dtos.Pets;
using Core.Result;

namespace Core.Interfaces
{
    public interface IPetService
    {
        Task<Service_Result<Pet_Response_Dto>> Create_Async(Create_Pet_Dto dto, string petOwnerId);
        Task<Service_Result<IReadOnlyList<Pet_Response_Dto>>> Get_My_PetsAsync(string petOwnerId);
        Task<Service_Result<Pet_Response_Dto>> Get_By_Id_Async(int petId, string petOwnerId);
        Task<Service_Result<Pet_Response_Dto>> Update_Async(int petId, Update_Pet_Dto dto, string petOwnerId);
        Task<Service_Result<bool>> Delete_Async(int petId, string petOwnerId);
    }
}
