using Core.Dtos.Marketplace;
using Core.Params;
using Core.Result;

namespace Core.Interfaces
{
    public interface IAnimal_Type_Service
    {
        Task<Service_Result<IReadOnlyList<Animal_Type_Response_Dto>>> Get_All_Async(Animal_Type_Params @params);
        Task<Service_Result<Animal_Type_Response_Dto>> Get_By_Id_Async(int id);
    }
}
