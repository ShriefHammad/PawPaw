using AutoMapper;
using BLL.Specifications.Marketplace;
using Core.Dtos.Marketplace;
using Core.Interfaces;
using Core.Params;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Marketplace
{
    public class Animal_Type_Service : IAnimal_Type_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public Animal_Type_Service(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Service_Result<IReadOnlyList<Animal_Type_Response_Dto>>> Get_All_Async(
            Animal_Type_Params @params)
        {
            var spec = new Animal_Types_Spec(@params);
            var items = await _uow.Repository<Animal_Type>().Get_All_With_Spec_Async(spec);

            var data = items
                .Select(a => _mapper.Map<Animal_Type_Response_Dto>(a))
                .ToList();

            return Service_Result<IReadOnlyList<Animal_Type_Response_Dto>>.Success(data);
        }

        public async Task<Service_Result<Animal_Type_Response_Dto>> Get_By_Id_Async(int id)
        {
            var spec = new Animal_Types_Spec(id);
            var animal_Type = await _uow.Repository<Animal_Type>().Get_By_Id_With_Spec_Async(spec);

            if (animal_Type is null)
                return Service_Result<Animal_Type_Response_Dto>.Failure("Animal type not found.", 404);

            return Service_Result<Animal_Type_Response_Dto>.Success(
                _mapper.Map<Animal_Type_Response_Dto>(animal_Type));
        }
    }
}
