using Core.Dtos.Marketplace;
using Core.Result;

namespace Core.Interfaces
{
    public interface IBasket_Service
    {
        Task<Service_Result<Basket_Response_Dto>> Get_My_Basket_Async(string user_id);
        Task<Service_Result<Basket_Response_Dto>> Add_Item_Async(string user_id, Basket_Add_Item_Dto dto);
        Task<Service_Result<Basket_Response_Dto>> Update_Item_Async(string user_id, int product_id, Basket_Update_Item_Dto dto);
        Task<Service_Result<Basket_Response_Dto>> Remove_Item_Async(string user_id, int product_id);
        Task<Service_Result<bool>> Clear_Async(string user_id);
    }
}
