using AutoMapper;
using Core.Dtos.Admin;
using Core.Dtos.Marketplace;
using Core.Interfaces;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Admin
{
    public class Admin_Category_Service : IAdmin_Category_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IFile_Service _file_Service;

        public Admin_Category_Service(IUnitOfWork uow, IMapper mapper, IFile_Service file_Service)
        {
            _uow = uow;
            _mapper = mapper;
            _file_Service = file_Service;
        }

        public async Task<Service_Result<IReadOnlyList<Category_Response_Dto>>> Get_All_Async(bool include_deleted)
        {
            var all = await _uow.Repository<Category>().Get_All_Async();

            var data = all
                .Where(c => include_deleted || !c.Is_Deleted)
                .OrderBy(c => c.Name)
                .Select(c => _mapper.Map<Category_Response_Dto>(c))
                .ToList();

            return Service_Result<IReadOnlyList<Category_Response_Dto>>.Success(data);
        }

        public async Task<Service_Result<Category_Response_Dto>> Create_Async(Category_Create_Dto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                Pic_Url = dto.Pic_Url
            };

            await _uow.Repository<Category>().Add_Async(category);
            await _uow.Complete_Async();

            return Service_Result<Category_Response_Dto>.Success(
                _mapper.Map<Category_Response_Dto>(category), 201);
        }

        public async Task<Service_Result<Category_Response_Dto>> Update_Async(int id, Category_Update_Dto dto)
        {
            var category = await _uow.Repository<Category>().Get_By_Id_Async(id);
            if (category is null || category.Is_Deleted)
                return Service_Result<Category_Response_Dto>.Failure("Category not found.", 404);

            category.Name = dto.Name;
            category.Description = dto.Description;

            if (!string.IsNullOrWhiteSpace(dto.Pic_Url))
            {
                _file_Service.Delete(category.Pic_Url);
                category.Pic_Url = dto.Pic_Url;
            }

            _uow.Repository<Category>().Update(category);
            await _uow.Complete_Async();

            return Service_Result<Category_Response_Dto>.Success(
                _mapper.Map<Category_Response_Dto>(category));
        }

        public async Task<Service_Result<bool>> Delete_Async(int id)
        {
            var category = await _uow.Repository<Category>().Get_By_Id_Async(id);
            if (category is null || category.Is_Deleted)
                return Service_Result<bool>.Failure("Category not found.", 404);

            category.Is_Deleted = true;
            _uow.Repository<Category>().Update(category);
            await _uow.Complete_Async();

            return Service_Result<bool>.Success(true);
        }
    }
}
