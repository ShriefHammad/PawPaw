using AutoMapper;
using BLL.Specifications.Admin;
using BLL.Specifications.Marketplace;
using Core.Dtos.Common;
using Core.Dtos.Marketplace;
using Core.Interfaces;
using Core.Params;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Marketplace
{
    public class Product_Service : IProduct_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IFile_Service _file_Service;

        public Product_Service(IUnitOfWork uow, IMapper mapper, IFile_Service file_Service)
        {
            _uow = uow;
            _mapper = mapper;
            _file_Service = file_Service;
        }

        public async Task<Service_Result<Paginated_Result<Product_Response_Dto>>> Get_All_Async(
            Product_Params @params)
        {
            var spec = new Product_Spec(@params);
            var products = await _uow.Repository<Product>().Get_All_With_Spec_Async(spec);

            var count_Spec = new Product_Count_Spec(@params);
            var total = await _uow.Repository<Product>().Count_Async(count_Spec);

            var data = products
                .Select(p => _mapper.Map<Product_Response_Dto>(p))
                .ToList();

            var result = new Paginated_Result<Product_Response_Dto>
            {
                Total_Count = total,
                Page_Index = @params.Page_Index,
                Page_Size = @params.Page_Size,
                Data = data
            };

            return Service_Result<Paginated_Result<Product_Response_Dto>>.Success(result);
        }

        public async Task<Service_Result<Product_Response_Dto>> Get_By_Id_Async(int id)
        {
            var spec = new Product_Spec(id);
            var product = await _uow.Repository<Product>().Get_By_Id_With_Spec_Async(spec);

            if (product is null)
                return Service_Result<Product_Response_Dto>.Failure("Product not found.", 404);

            return Service_Result<Product_Response_Dto>.Success(
                _mapper.Map<Product_Response_Dto>(product));
        }

        public async Task<Service_Result<Product_Response_Dto>> Create_Async(
            Product_Create_Dto dto, string seller_id)
        {
            var animal_Type = await _uow.Repository<Animal_Type>().Get_By_Id_Async(dto.Animal_Type_Id);
            if (animal_Type is null || animal_Type.Is_Deleted)
                return Service_Result<Product_Response_Dto>.Failure("Animal type not found.", 400);

            var product = new Product
            {
                Animal_Type_Id = dto.Animal_Type_Id,
                Seller_Id = seller_id,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Pic_Url = dto.Pic_Url
            };

            await _uow.Repository<Product>().Add_Async(product);
            await _uow.Complete_Async();

            var saved = await _uow.Repository<Product>()
                .Get_By_Id_With_Spec_Async(new Product_Spec(product.Product_Id));
            return Service_Result<Product_Response_Dto>.Success(
                _mapper.Map<Product_Response_Dto>(saved!), 201);
        }

        public async Task<Service_Result<Product_Response_Dto>> Update_Async(
            int id, Product_Update_Dto dto, string user_id)
        {
            var product = await _uow.Repository<Product>()
                .Get_By_Id_With_Spec_Async(new Product_Spec(id));

            if (product is null)
                return Service_Result<Product_Response_Dto>.Failure("Product not found.", 404);

            if (product.Seller_Id != user_id)
                return Service_Result<Product_Response_Dto>.Failure(
                    "You can only edit your own products.", 403);

            var animal_Type = await _uow.Repository<Animal_Type>().Get_By_Id_Async(dto.Animal_Type_Id);
            if (animal_Type is null || animal_Type.Is_Deleted)
                return Service_Result<Product_Response_Dto>.Failure("Animal type not found.", 400);

            product.Animal_Type_Id = dto.Animal_Type_Id;
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;

            if (!string.IsNullOrWhiteSpace(dto.Pic_Url))
            {
                _file_Service.Delete(product.Pic_Url);
                product.Pic_Url = dto.Pic_Url;
            }

            _uow.Repository<Product>().Update(product);
            await _uow.Complete_Async();

            var refreshed = await _uow.Repository<Product>()
                .Get_By_Id_With_Spec_Async(new Product_Spec(id));
            return Service_Result<Product_Response_Dto>.Success(
                _mapper.Map<Product_Response_Dto>(refreshed!));
        }

        public async Task<Service_Result<bool>> Delete_Async(int id, string user_id)
        {
            var product = await _uow.Repository<Product>().Get_By_Id_Async(id);

            if (product is null || product.Is_Deleted)
                return Service_Result<bool>.Failure("Product not found.", 404);

            if (product.Seller_Id != user_id)
                return Service_Result<bool>.Failure(
                    "You can only delete your own products.", 403);

            product.Is_Deleted = true;
            _uow.Repository<Product>().Update(product);
            await _uow.Complete_Async();

            return Service_Result<bool>.Success(true);
        }

        public async Task<Paginated_Result<Product_Response_Dto>> Get_All_For_Admin_Async(Admin_Product_Params @params)
        {
            var spec = new Products_For_Admin_Spec(@params);
            var products = await _uow.Repository<Product>().Get_All_With_Spec_Async(spec);

            var count_Spec = new Products_For_Admin_Count_Spec(@params);
            var total = await _uow.Repository<Product>().Count_Async(count_Spec);

            var data = products
                .Select(p => _mapper.Map<Product_Response_Dto>(p))
                .ToList();

            return new Paginated_Result<Product_Response_Dto>
            {
                Total_Count = total,
                Page_Index = @params.Page_Index,
                Page_Size = @params.Page_Size,
                Data = data
            };
        }

        public async Task<Service_Result<bool>> Delete_As_Admin_Async(int id)
        {
            var product = await _uow.Repository<Product>().Get_By_Id_Async(id);

            if (product is null || product.Is_Deleted)
                return Service_Result<bool>.Failure("Product not found.", 404);

            product.Is_Deleted = true;
            _uow.Repository<Product>().Update(product);
            await _uow.Complete_Async();

            return Service_Result<bool>.Success(true);
        }
    }
}
