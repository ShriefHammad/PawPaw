using Core.Dtos.Common;
using Core.Dtos.Marketplace;
using Core.Params;
using Core.Result;

namespace Core.Interfaces
{
    public interface IProduct_Service
    {
        Task<Service_Result<Paginated_Result<Product_Response_Dto>>> Get_All_Async(Product_Params @params);
        Task<Service_Result<Product_Response_Dto>> Get_By_Id_Async(int id);
        Task<Service_Result<Product_Response_Dto>> Create_Async(Product_Create_Dto dto, string seller_id);
        Task<Service_Result<Product_Response_Dto>> Update_Async(int id, Product_Update_Dto dto, string user_id);
        Task<Service_Result<bool>> Delete_Async(int id, string user_id);

        // Admin: see all products (optionally including soft-deleted) and delete any product.
        Task<Paginated_Result<Product_Response_Dto>> Get_All_For_Admin_Async(Admin_Product_Params @params);

        Task<Service_Result<bool>> Delete_As_Admin_Async(int id);
    }
}
