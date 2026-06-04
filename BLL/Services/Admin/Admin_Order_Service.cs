using AutoMapper;
using BLL.Specifications.Admin;
using Core.Constants;
using Core.Dtos.Admin;
using Core.Dtos.Common;
using Core.Interfaces;
using Core.Params;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Admin
{
    public class Admin_Order_Service : IAdmin_Order_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public Admin_Order_Service(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Paginated_Result<Admin_Order_Response_Dto>> Get_All_Async(Admin_Order_Params @params)
        {
            var spec = new Orders_For_Admin_Spec(@params);
            var orders = await _uow.Repository<Order>().Get_All_With_Spec_Async(spec);

            var count_Spec = new Orders_For_Admin_Count_Spec(@params);
            var total = await _uow.Repository<Order>().Count_Async(count_Spec);

            var data = orders
                .Select(o => _mapper.Map<Admin_Order_Response_Dto>(o))
                .ToList();

            return new Paginated_Result<Admin_Order_Response_Dto>
            {
                Total_Count = total,
                Page_Index = @params.Page_Index,
                Page_Size = @params.Page_Size,
                Data = data
            };
        }

        public async Task<Service_Result<Admin_Order_Response_Dto>> Get_By_Id_Async(int id)
        {
            var order = await _uow.Repository<Order>()
                .Get_By_Id_With_Spec_Async(new Orders_For_Admin_Spec(id));

            if (order is null)
                return Service_Result<Admin_Order_Response_Dto>.Failure("Order not found.", 404);

            return Service_Result<Admin_Order_Response_Dto>.Success(
                _mapper.Map<Admin_Order_Response_Dto>(order));
        }

        public async Task<Service_Result<Admin_Order_Response_Dto>> Update_Status_Async(
            int id, Admin_Order_Status_Update_Dto dto)
        {
            if (!Order_Status_Constants.Is_Valid_Status(dto.Status))
                return Service_Result<Admin_Order_Response_Dto>.Failure(
                    $"Invalid status. Allowed: {string.Join(", ", Order_Status_Constants.All)}.", 400);

            var order = await _uow.Repository<Order>().Get_By_Id_Async(id);
            if (order is null)
                return Service_Result<Admin_Order_Response_Dto>.Failure("Order not found.", 404);

            if (order.Status == dto.Status)
                return Service_Result<Admin_Order_Response_Dto>.Failure(
                    $"Order is already in status '{dto.Status}'.", 400);

            if (!Order_Status_Constants.Is_Valid_Transition(order.Status, dto.Status))
                return Service_Result<Admin_Order_Response_Dto>.Failure(
                    $"Cannot transition from '{order.Status}' to '{dto.Status}'.", 400);

            order.Status = dto.Status;
            _uow.Repository<Order>().Update(order);
            await _uow.Complete_Async();

            var refreshed = await _uow.Repository<Order>()
                .Get_By_Id_With_Spec_Async(new Orders_For_Admin_Spec(id));

            return Service_Result<Admin_Order_Response_Dto>.Success(
                _mapper.Map<Admin_Order_Response_Dto>(refreshed!));
        }
    }
}
