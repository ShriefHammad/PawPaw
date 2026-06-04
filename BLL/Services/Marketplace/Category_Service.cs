using AutoMapper;
using Core.Dtos.Marketplace;
using Core.Interfaces;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Marketplace
{
    public class Category_Service : ICategory_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public Category_Service(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Service_Result<IReadOnlyList<Category_Response_Dto>>> Get_All_Async()
        {
            var all = await _uow.Repository<Category>().Get_All_Async();
            var data = all
                .Where(c => !c.Is_Deleted)
                .OrderBy(c => c.Name)
                .Select(c => _mapper.Map<Category_Response_Dto>(c))
                .ToList();

            return Service_Result<IReadOnlyList<Category_Response_Dto>>.Success(data);
        }

        public async Task<Service_Result<Category_Response_Dto>> Get_By_Id_Async(int id)
        {
            var category = await _uow.Repository<Category>().Get_By_Id_Async(id);
            if (category is null || category.Is_Deleted)
                return Service_Result<Category_Response_Dto>.Failure("Category not found.", 404);

            return Service_Result<Category_Response_Dto>.Success(
                _mapper.Map<Category_Response_Dto>(category));
        }
    }
}
