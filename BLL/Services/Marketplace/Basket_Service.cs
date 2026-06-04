using AutoMapper;
using BLL.Specifications.Marketplace;
using Core.Dtos.Marketplace;
using Core.Interfaces;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Marketplace
{
    public class Basket_Service : IBasket_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public Basket_Service(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Service_Result<Basket_Response_Dto>> Get_My_Basket_Async(string user_id)
        {
            var basket = await Build_Basket_Response_Async(user_id);
            return Service_Result<Basket_Response_Dto>.Success(basket);
        }

        public async Task<Service_Result<Basket_Response_Dto>> Add_Item_Async(
            string user_id, Basket_Add_Item_Dto dto)
        {
            var product = await _uow.Repository<Product>().Get_By_Id_Async(dto.Product_Id);
            if (product is null || product.Is_Deleted)
                return Service_Result<Basket_Response_Dto>.Failure("Product not found.", 404);

            var existing = await _uow.Repository<Basket>()
                .Get_By_Id_With_Spec_Async(new Basket_For_User_Spec(user_id, dto.Product_Id));

            if (existing is null)
            {
                var item = new Basket
                {
                    User_Id = user_id,
                    Product_Id = dto.Product_Id,
                    Quantity = dto.Quantity,
                    Added_At = DateTime.UtcNow
                };
                await _uow.Repository<Basket>().Add_Async(item);
            }
            else
            {
                existing.Quantity += dto.Quantity;
                _uow.Repository<Basket>().Update(existing);
            }

            await _uow.Complete_Async();

            var basket = await Build_Basket_Response_Async(user_id);
            return Service_Result<Basket_Response_Dto>.Success(basket);
        }

        public async Task<Service_Result<Basket_Response_Dto>> Update_Item_Async(
            string user_id, int product_id, Basket_Update_Item_Dto dto)
        {
            var existing = await _uow.Repository<Basket>()
                .Get_By_Id_With_Spec_Async(new Basket_For_User_Spec(user_id, product_id));

            if (existing is null)
                return Service_Result<Basket_Response_Dto>.Failure("Item not found in basket.", 404);

            existing.Quantity = dto.Quantity;
            _uow.Repository<Basket>().Update(existing);
            await _uow.Complete_Async();

            var basket = await Build_Basket_Response_Async(user_id);
            return Service_Result<Basket_Response_Dto>.Success(basket);
        }

        public async Task<Service_Result<Basket_Response_Dto>> Remove_Item_Async(
            string user_id, int product_id)
        {
            var existing = await _uow.Repository<Basket>()
                .Get_By_Id_With_Spec_Async(new Basket_For_User_Spec(user_id, product_id));

            if (existing is null)
                return Service_Result<Basket_Response_Dto>.Failure("Item not found in basket.", 404);

            existing.Is_Deleted = true;
            _uow.Repository<Basket>().Update(existing);
            await _uow.Complete_Async();

            var basket = await Build_Basket_Response_Async(user_id);
            return Service_Result<Basket_Response_Dto>.Success(basket);
        }

        public async Task<Service_Result<bool>> Clear_Async(string user_id)
        {
            var items = await _uow.Repository<Basket>()
                .Get_All_With_Spec_Async(new Basket_For_User_Spec(user_id));

            foreach (var item in items)
            {
                item.Is_Deleted = true;
                _uow.Repository<Basket>().Update(item);
            }

            await _uow.Complete_Async();
            return Service_Result<bool>.Success(true);
        }

        private async Task<Basket_Response_Dto> Build_Basket_Response_Async(string user_id)
        {
            var items = await _uow.Repository<Basket>()
                .Get_All_With_Spec_Async(new Basket_For_User_Spec(user_id));

            var item_Dtos = items
                .Where(b => b.Product is not null && !b.Product.Is_Deleted)
                .Select(b => _mapper.Map<Basket_Item_Response_Dto>(b))
                .ToList();

            return new Basket_Response_Dto
            {
                User_Id = user_id,
                Items = item_Dtos,
                Total_Items = item_Dtos.Sum(i => i.Quantity),
                Total_Price = item_Dtos.Sum(i => i.Line_Total)
            };
        }
    }
}
