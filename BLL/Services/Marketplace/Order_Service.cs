using AutoMapper;
using BLL.Specifications.Marketplace;
using Core.Dtos.Marketplace;
using Core.Interfaces;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Marketplace
{
    public class Order_Service : IOrder_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public Order_Service(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Service_Result<IReadOnlyList<Order_Response_Dto>>> Checkout_Async(string user_id)
        {
            var basket_Items = await _uow.Repository<Basket>()
                .Get_All_With_Spec_Async(new Basket_For_User_Spec(user_id));

            var checkoutable = basket_Items
                .Where(b => b.Product is not null && !b.Product.Is_Deleted)
                .ToList();

            if (checkoutable.Count == 0)
                return Service_Result<IReadOnlyList<Order_Response_Dto>>.Failure(
                    "Your basket is empty.", 400);

            var now = DateTime.UtcNow;
            var created_Orders = new List<Order>();

            foreach (var item in checkoutable)
            {
                var order = new Order
                {
                    User_Id = user_id,
                    Product_Id = item.Product_Id,
                    Quantity = item.Quantity,
                    Status = "Pending",
                    Created_At = now
                };
                await _uow.Repository<Order>().Add_Async(order);
                created_Orders.Add(order);

                item.Is_Deleted = true;
                _uow.Repository<Basket>().Update(item);
            }

            await _uow.Complete_Async();

            var ids = created_Orders.Select(o => o.Order_Id).ToHashSet();
            var saved = await _uow.Repository<Order>()
                .Get_All_With_Spec_Async(new Orders_For_User_Spec(user_id));

            var data = saved
                .Where(o => ids.Contains(o.Order_Id))
                .OrderByDescending(o => o.Created_At)
                .Select(o => _mapper.Map<Order_Response_Dto>(o))
                .ToList();

            return Service_Result<IReadOnlyList<Order_Response_Dto>>.Success(data, 201);
        }

        public async Task<Service_Result<IReadOnlyList<Order_Response_Dto>>> Get_My_Orders_Async(string user_id)
        {
            var orders = await _uow.Repository<Order>()
                .Get_All_With_Spec_Async(new Orders_For_User_Spec(user_id));

            var data = orders
                .Select(o => _mapper.Map<Order_Response_Dto>(o))
                .ToList();

            return Service_Result<IReadOnlyList<Order_Response_Dto>>.Success(data);
        }

        public async Task<Service_Result<Order_Response_Dto>> Get_By_Id_Async(int id, string user_id)
        {
            var order = await _uow.Repository<Order>()
                .Get_By_Id_With_Spec_Async(new Orders_For_User_Spec(id, user_id));

            if (order is null)
                return Service_Result<Order_Response_Dto>.Failure("Order not found.", 404);

            return Service_Result<Order_Response_Dto>.Success(
                _mapper.Map<Order_Response_Dto>(order));
        }
    }
}
