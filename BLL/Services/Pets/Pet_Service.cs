using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Core.Dtos.Pets;
using Core.Interfaces;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Pets
{
    public class Pet_Service : IPetService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public Pet_Service(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Service_Result<Pet_Response_Dto>> Create_Async(Create_Pet_Dto dto, string petOwnerId)
        {
            // Check if the user exists as a Pet_Owner
            var allOwners = await _uow.Repository<Pet_Owner>().Get_All_Async();
            var owner = allOwners.FirstOrDefault(po => po.Id == petOwnerId);
            if (owner == null)
                return Service_Result<Pet_Response_Dto>.Failure("Only pet owners can add pets.", 403);

            var pet = new Pet
            {
                Pet_Owner_Id = petOwnerId,
                Name = dto.Name,
                Type = dto.Type,
                Age = dto.Age,
                Gender = dto.Gender,
                Photo = dto.Photo
            };

            await _uow.Repository<Pet>().Add_Async(pet);
            await _uow.Complete_Async();

            var dtoResult = _mapper.Map<Pet_Response_Dto>(pet);
            return Service_Result<Pet_Response_Dto>.Success(dtoResult, 201);
        }

        public async Task<Service_Result<IReadOnlyList<Pet_Response_Dto>>> Get_My_PetsAsync(string petOwnerId)
        {
            var allPets = await _uow.Repository<Pet>().Get_All_Async();
            var pets = allPets
                .Where(p => p.Pet_Owner_Id == petOwnerId && !p.Is_Deleted)
                .ToList();

            var dtos = _mapper.Map<IReadOnlyList<Pet_Response_Dto>>(pets);
            return Service_Result<IReadOnlyList<Pet_Response_Dto>>.Success(dtos);
        }

        public async Task<Service_Result<Pet_Response_Dto>> Get_By_Id_Async(int petId, string petOwnerId)
        {
            var allPets = await _uow.Repository<Pet>().Get_All_Async();
            var pet = allPets.FirstOrDefault(p => p.Pet_Id == petId && p.Pet_Owner_Id == petOwnerId && !p.Is_Deleted);

            if (pet == null)
                return Service_Result<Pet_Response_Dto>.Failure("Pet not found.", 404);

            var dto = _mapper.Map<Pet_Response_Dto>(pet);
            return Service_Result<Pet_Response_Dto>.Success(dto);
        }

        public async Task<Service_Result<Pet_Response_Dto>> Update_Async(int petId, Update_Pet_Dto dto, string petOwnerId)
        {
            var pet = await _uow.Repository<Pet>().Get_By_Id_Async(petId);
            if (pet == null || pet.Pet_Owner_Id != petOwnerId || pet.Is_Deleted)
                return Service_Result<Pet_Response_Dto>.Failure("Pet not found.", 404);

            if (dto.Name != null) pet.Name = dto.Name;
            if (dto.Type != null) pet.Type = dto.Type;
            if (dto.Age.HasValue) pet.Age = dto.Age.Value;
            if (dto.Gender != null) pet.Gender = dto.Gender;
            if (dto.Photo != null) pet.Photo = dto.Photo;

            _uow.Repository<Pet>().Update(pet);
            await _uow.Complete_Async();

            var updatedDto = _mapper.Map<Pet_Response_Dto>(pet);
            return Service_Result<Pet_Response_Dto>.Success(updatedDto);
        }

        public async Task<Service_Result<bool>> Delete_Async(int petId, string petOwnerId)
        {
            var pet = await _uow.Repository<Pet>().Get_By_Id_Async(petId);
            if (pet == null || pet.Pet_Owner_Id != petOwnerId)
                return Service_Result<bool>.Failure("Pet not found.", 404);

            pet.Is_Deleted = true;
            _uow.Repository<Pet>().Update(pet);
            await _uow.Complete_Async();

            return Service_Result<bool>.Success(true);
        }
    }
}