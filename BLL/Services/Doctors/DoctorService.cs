using AutoMapper;
using BLL.Specifications.Admin;
using BLL.Specifications.Doctors;
using Core.Constants;
using Core.Dtos.Common;
using Core.Dtos.Doctors;
using Core.Interfaces;
using Core.Params;
using Core.Result;
using DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace BLL.Services.Doctors
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unit_Of_Work;
        private readonly UserManager<User> _user_Manager;
        private readonly IMapper _mapper;

        public DoctorService(IUnitOfWork unit_Of_Work, UserManager<User> user_Manager, IMapper mapper)
        {
            _unit_Of_Work = unit_Of_Work;
            _user_Manager = user_Manager;
            _mapper = mapper;
        }

        public async Task<Paginated_Result<Doctor_Response_Dto>> Get_All_Async(Doctor_Params doctorParams)
        {
            var spec = new Doctor_With_Details_Spec(doctorParams);
            var doctors = await _unit_Of_Work.Repository<Vet>().Get_All_With_Spec_Async(spec);

            var count_Spec = new Doctor_Count_Spec(doctorParams);
            var total_Count = await _unit_Of_Work.Repository<Vet>().Count_Async(count_Spec);

            var data = _mapper.Map<IReadOnlyList<Doctor_Response_Dto>>(doctors);

            return new Paginated_Result<Doctor_Response_Dto>
            {
                Total_Count = total_Count,
                Page_Index = doctorParams.Page_Index,
                Page_Size = doctorParams.Page_Size,
                Data = data
            };
        }

        public async Task<Service_Result<Doctor_Response_Dto>> Get_By_Id_Async(string id)
        {
            var spec = new Doctor_With_Details_Spec(id);
            var vet = await _unit_Of_Work.Repository<Vet>().Get_By_Id_With_Spec_Async(spec);

            if (vet is null)
                return Service_Result<Doctor_Response_Dto>.Failure("Doctor not found.", 404);

            return Service_Result<Doctor_Response_Dto>.Success(_mapper.Map<Doctor_Response_Dto>(vet));
        }

        public async Task<Service_Result<Doctor_Response_Dto>> Create_Async(Doctor_Create_Dto dto)
        {
            if (await _user_Manager.FindByEmailAsync(dto.Email) is not null)
                return Service_Result<Doctor_Response_Dto>.Failure("A user with this email already exists.", 409);

            if (await _user_Manager.FindByNameAsync(dto.User_Name) is not null)
                return Service_Result<Doctor_Response_Dto>.Failure("A user with this username already exists.", 409);

            var vet = new Vet
            {
                Full_Name = dto.Full_Name,
                UserName = dto.User_Name,
                Email = dto.Email,
                PhoneNumber = dto.Phone_Number,
                Profile_Photo = dto.Profile_Photo,
                Specialization = dto.Specialization,
                CV = dto.CV,
                Vet_Availabilities = dto.Working_Hours.Select(wh => new Vet_Availability
                {
                    Day_Of_Week = wh.Day_Of_Week,
                    Start_Time = wh.Start_Time,
                    End_Time = wh.End_Time
                }).ToList()
            };

            var create_Result = await _user_Manager.CreateAsync(vet, dto.Password);
            if (!create_Result.Succeeded)
                return Service_Result<Doctor_Response_Dto>.Failure(
                    create_Result.Errors.Select(e => e.Description), 400);

            await _user_Manager.AddToRoleAsync(vet, Roles_Constants.User);

            var spec = new Doctor_With_Details_Spec(vet.Id);
            var created_Vet = await _unit_Of_Work.Repository<Vet>().Get_By_Id_With_Spec_Async(spec);

            return Service_Result<Doctor_Response_Dto>.Success(
                _mapper.Map<Doctor_Response_Dto>(created_Vet), 201);
        }

        public async Task<Service_Result<Doctor_Response_Dto>> Update_Async(string id, Doctor_Update_Dto dto)
        {
            var spec = new Doctor_With_Details_Spec(id);
            var vet = await _unit_Of_Work.Repository<Vet>().Get_By_Id_With_Spec_Async(spec);

            if (vet is null)
                return Service_Result<Doctor_Response_Dto>.Failure("Doctor not found.", 404);

            if (dto.Full_Name is not null) vet.Full_Name = dto.Full_Name;
            if (dto.Phone_Number is not null) vet.PhoneNumber = dto.Phone_Number;
            if (dto.Profile_Photo is not null) vet.Profile_Photo = dto.Profile_Photo;
            if (dto.Specialization is not null) vet.Specialization = dto.Specialization;
            if (dto.CV is not null) vet.CV = dto.CV;

            if (dto.Working_Hours is not null)
            {
                foreach (var avail in vet.Vet_Availabilities)
                    avail.Is_Deleted = true;

                foreach (var wh in dto.Working_Hours)
                {
                    vet.Vet_Availabilities.Add(new Vet_Availability
                    {
                        Vet_Id = vet.Id,
                        Day_Of_Week = wh.Day_Of_Week,
                        Start_Time = wh.Start_Time,
                        End_Time = wh.End_Time
                    });
                }
            }

            var update_Result = await _user_Manager.UpdateAsync(vet);
            if (!update_Result.Succeeded)
                return Service_Result<Doctor_Response_Dto>.Failure(
                    update_Result.Errors.Select(e => e.Description), 400);

            await _unit_Of_Work.Complete_Async();

            var updated_Spec = new Doctor_With_Details_Spec(id);
            var updated_Vet = await _unit_Of_Work.Repository<Vet>().Get_By_Id_With_Spec_Async(updated_Spec);

            return Service_Result<Doctor_Response_Dto>.Success(_mapper.Map<Doctor_Response_Dto>(updated_Vet));
        }

        public async Task<Service_Result<bool>> Delete_Async(string id)
        {
            var spec = new Doctor_With_Details_Spec(id);
            var vet = await _unit_Of_Work.Repository<Vet>().Get_By_Id_With_Spec_Async(spec);

            if (vet is null)
                return Service_Result<bool>.Failure("Doctor not found.", 404);

            vet.Is_Deleted = true;

            var update_Result = await _user_Manager.UpdateAsync(vet);
            if (!update_Result.Succeeded)
                return Service_Result<bool>.Failure(
                    update_Result.Errors.Select(e => e.Description), 400);

            return Service_Result<bool>.Success(true);
        }

        public async Task<Paginated_Result<Doctor_Response_Dto>> Get_All_For_Admin_Async(Admin_Doctor_Params @params)
        {
            var spec = new Doctors_For_Admin_Spec(@params);
            var doctors = await _unit_Of_Work.Repository<Vet>().Get_All_With_Spec_Async(spec);

            var count_Spec = new Doctors_For_Admin_Count_Spec(@params);
            var total = await _unit_Of_Work.Repository<Vet>().Count_Async(count_Spec);

            return new Paginated_Result<Doctor_Response_Dto>
            {
                Total_Count = total,
                Page_Index = @params.Page_Index,
                Page_Size = @params.Page_Size,
                Data = _mapper.Map<IReadOnlyList<Doctor_Response_Dto>>(doctors)
            };
        }
        public async Task<Service_Result<Doctor_Response_Dto>> Get_My_ProfileAsync(string currentUserId)
        {
            var spec = new Doctor_With_Details_Spec(currentUserId);
            var vet = await _unit_Of_Work.Repository<Vet>().Get_By_Id_With_Spec_Async(spec);
            if (vet == null)
                return Service_Result<Doctor_Response_Dto>.Failure("Doctor not found.", 404);
            return Service_Result<Doctor_Response_Dto>.Success(_mapper.Map<Doctor_Response_Dto>(vet));
        }
    }
}
