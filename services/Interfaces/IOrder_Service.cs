using Core.Dtos.Marketplace;
using Core.Result;

namespace Core.Interfaces
{
    public interface IOrder_Service
    {
        Task<Service_Result<IReadOnlyList<Order_Response_Dto>>> Checkout_Async(string user_id);
        Task<Service_Result<IReadOnlyList<Order_Response_Dto>>> Get_My_Orders_Async(string user_id);
        Task<Service_Result<Order_Response_Dto>> Get_By_Id_Async(int id, string user_id);
    }
}
