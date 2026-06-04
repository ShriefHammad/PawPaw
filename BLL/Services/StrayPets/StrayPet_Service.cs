using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Core.Dtos.StrayPets;
using Core.Interfaces;
using Core.Result;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services.StrayPets
{
    public class StrayPet_Service : IStrayPet_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IFile_Service _fileService;

        public StrayPet_Service(IUnitOfWork uow, IMapper mapper, IFile_Service fileService)
        {
            _uow = uow;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<Service_Result<StrayPet_Response_Dto>> Create_Async(Create_StrayPet_Dto dto, string currentUserId)
        {
            if (string.IsNullOrWhiteSpace(dto.Description))
                return Service_Result<StrayPet_Response_Dto>.Failure("Description is required.", 400);

            if (dto.Photo == null || dto.Photo.Length == 0)
                return Service_Result<StrayPet_Response_Dto>.Failure("Photo is required.", 400);

            using var stream = dto.Photo.OpenReadStream();
            var photoUrl = await _fileService.Save_Async(stream, dto.Photo.FileName, "straypets");

            var strayPet = new StrayPet
            {
                Photo = photoUrl,
                Description = dto.Description,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Status = "Reported"
            };

            await _uow.Repository<StrayPet>().Add_Async(strayPet);
            await _uow.Complete_Async();

            var dtoResult = _mapper.Map<StrayPet_Response_Dto>(strayPet);
            return Service_Result<StrayPet_Response_Dto>.Success(dtoResult, 201);
        }

        public async Task<Service_Result<IReadOnlyList<StrayPet_Response_Dto>>> Get_Nearby_Async(double lat, double lng, double radiusInKm, string? status = null)
        {
            var all = await _uow.Repository<StrayPet>().Get_All_Async();

            var filtered = all
                .Where(p => status == null || p.Status == status)
                .Where(p => CalculateDistance(lat, lng, p.Latitude, p.Longitude) <= radiusInKm)
                .OrderBy(p => CalculateDistance(lat, lng, p.Latitude, p.Longitude))
                .ToList();

            var dtos = _mapper.Map<IReadOnlyList<StrayPet_Response_Dto>>(filtered);
            return Service_Result<IReadOnlyList<StrayPet_Response_Dto>>.Success(dtos);
        }

        public async Task<Service_Result<StrayPet_Response_Dto>> Update_Status_Async(int id, Update_StrayPet_Status_Dto dto, string currentUserId)
        {
            var strayPet = await _uow.Repository<StrayPet>().Get_By_Id_Async(id);
            if (strayPet == null)
                return Service_Result<StrayPet_Response_Dto>.Failure("Stray pet not found.", 404);

            if (strayPet.Status != "Reported")
                return Service_Result<StrayPet_Response_Dto>.Failure("Only reported stray pets can be picked up.", 400);

            strayPet.Status = dto.Status;
            strayPet.PickedUp_By = currentUserId;

            _uow.Repository<StrayPet>().Update(strayPet);
            await _uow.Complete_Async();

            var dtoResult = _mapper.Map<StrayPet_Response_Dto>(strayPet);
            return Service_Result<StrayPet_Response_Dto>.Success(dtoResult);
        }

        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Earth radius in km
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private double ToRadians(double deg) => deg * Math.PI / 180;
    }
}
