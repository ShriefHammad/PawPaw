using AutoMapper;
using BLL.Specifications.Appointments;
using Core.Dtos.Appointments;
using Core.Interfaces;
using Core.Result;
using DAL.Models;

namespace BLL.Services.Appointments
{
    public class Appointment_Service : IAppointment_Service
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public Appointment_Service(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Service_Result<IReadOnlyList<Appointment_Response_Dto>>> Get_My_AppointmentsAsync(string currentUserId)
        {
            // Check if user is Pet_Owner by checking Pet_Owner table
            var petOwners = await _uow.Repository<Pet_Owner>().Get_All_Async();
            bool isPetOwner = petOwners.Any(po => po.Id == currentUserId);
            var spec = new Appointment_With_Includes_Spec(currentUserId, isPetOwner);
            var appointments = await _uow.Repository<Appointment>().Get_All_With_Spec_Async(spec);
            var dtos = _mapper.Map<IReadOnlyList<Appointment_Response_Dto>>(appointments);
            return Service_Result<IReadOnlyList<Appointment_Response_Dto>>.Success(dtos);
        }

        public async Task<Service_Result<IReadOnlyList<Appointment_Response_Dto>>> Get_Appointments_For_VetAsync(string vetId, string currentUserId, string currentUserRole)
        {
            if (currentUserId != vetId && currentUserRole != "Admin")
                return Service_Result<IReadOnlyList<Appointment_Response_Dto>>.Failure("You are not authorized to view these appointments.", 403);

            var spec = new Appointment_With_Includes_Spec(vetId);
            var appointments = await _uow.Repository<Appointment>().Get_All_With_Spec_Async(spec);
            var dtos = _mapper.Map<IReadOnlyList<Appointment_Response_Dto>>(appointments);
            return Service_Result<IReadOnlyList<Appointment_Response_Dto>>.Success(dtos);
        }

        public async Task<Service_Result<Appointment_Response_Dto>> Create_Async(Create_Appointment_Dto dto, string currentUserId)
        {
            // Check if user exists as Pet_Owner
            var petOwners = await _uow.Repository<Pet_Owner>().Get_All_Async();
            var petOwner = petOwners.FirstOrDefault(po => po.Id == currentUserId);
            if (petOwner == null)
                return Service_Result<Appointment_Response_Dto>.Failure("Only pet owners can create appointments.", 403);

            // Check if vet exists and not deleted
            var vets = await _uow.Repository<Vet>().Get_All_Async();
            var vet = vets.FirstOrDefault(v => v.Id == dto.Vet_Id && !v.Is_Deleted);
            if (vet == null)
                return Service_Result<Appointment_Response_Dto>.Failure("Vet not found.", 404);

            // Overlap check using spec
            var overlapSpec = new Appointment_Overlap_Spec(dto.Vet_Id, dto.Date);
            var overlapping = await _uow.Repository<Appointment>().Get_All_With_Spec_Async(overlapSpec);
            if (overlapping.Any())
                return Service_Result<Appointment_Response_Dto>.Failure("This time slot is already booked.", 409);

            // Availability check using spec
            var dayOfWeek = dto.Date.DayOfWeek.ToString();
            var availSpec = new Vet_Availability_Spec(dto.Vet_Id, dayOfWeek);
            var availabilityList = await _uow.Repository<Vet_Availability>().Get_All_With_Spec_Async(availSpec);
            var availability = availabilityList.FirstOrDefault();
            if (availability == null)
                return Service_Result<Appointment_Response_Dto>.Failure("Vet is not available on this day.", 400);

            var timeSpan = dto.Date.TimeOfDay;
            if (timeSpan < availability.Start_Time || timeSpan > availability.End_Time)
                return Service_Result<Appointment_Response_Dto>.Failure("Appointment time is outside vet's working hours.", 400);

            var appointment = new Appointment
            {
                Pet_Owner_Id = currentUserId,
                Vet_Id = dto.Vet_Id,
                Date = dto.Date,
                Status = "Pending",
                Created_At = DateTime.UtcNow
            };

            await _uow.Repository<Appointment>().Add_Async(appointment);
            await _uow.Complete_Async();

            var fetchSpec = new Appointment_With_Includes_Spec(appointment.Appointment_Id);
            var saved = (await _uow.Repository<Appointment>().Get_All_With_Spec_Async(fetchSpec)).FirstOrDefault();
            var dtoResult = _mapper.Map<Appointment_Response_Dto>(saved);
            return Service_Result<Appointment_Response_Dto>.Success(dtoResult, 201);
        }

        public async Task<Service_Result<Appointment_Response_Dto>> Update_Status_Async(int appointmentId, Update_Appointment_Status_Dto dto, string currentUserId, string currentUserRole)
        {
            var spec = new Appointment_With_Includes_Spec(appointmentId);
            var appointment = (await _uow.Repository<Appointment>().Get_All_With_Spec_Async(spec)).FirstOrDefault();
            if (appointment == null)
                return Service_Result<Appointment_Response_Dto>.Failure("Appointment not found.", 404);

            if (currentUserId != appointment.Vet_Id && currentUserRole != "Admin")
                return Service_Result<Appointment_Response_Dto>.Failure("You are not authorized to update this appointment status.", 403);

            var allowedStatuses = new[] { "Confirmed", "Completed", "Cancelled" };
            if (!allowedStatuses.Contains(dto.Status))
                return Service_Result<Appointment_Response_Dto>.Failure($"Status must be one of: {string.Join(", ", allowedStatuses)}", 400);

            appointment.Status = dto.Status;
            _uow.Repository<Appointment>().Update(appointment);
            await _uow.Complete_Async();

            var updatedDto = _mapper.Map<Appointment_Response_Dto>(appointment);
            return Service_Result<Appointment_Response_Dto>.Success(updatedDto);
        }

        public async Task<Service_Result<bool>> Cancel_Async(int appointmentId, string currentUserId, string currentUserRole)
        {
            var appointment = await _uow.Repository<Appointment>().Get_By_Id_Async(appointmentId);
            if (appointment == null || appointment.Is_Deleted)
                return Service_Result<bool>.Failure("Appointment not found.", 404);

            if (currentUserId != appointment.Pet_Owner_Id && currentUserId != appointment.Vet_Id && currentUserRole != "Admin")
                return Service_Result<bool>.Failure("You are not authorized to cancel this appointment.", 403);

            appointment.Is_Deleted = true;
            _uow.Repository<Appointment>().Update(appointment);
            await _uow.Complete_Async();
            return Service_Result<bool>.Success(true);
        }
        public async Task<Service_Result<IReadOnlyList<Patient_Summary_Dto>>> Get_My_PatientsAsync(string doctorId)
        {
            // Verify the user is a doctor (exists in Vet table)
            var vets = await _uow.Repository<Vet>().Get_All_Async();
            var vet = vets.FirstOrDefault(v => v.Id == doctorId && !v.Is_Deleted);
            if (vet == null)
                return Service_Result<IReadOnlyList<Patient_Summary_Dto>>.Failure("User is not a doctor or not found.", 404);

            // Get all appointments for this doctor
            var spec = new Appointment_With_Includes_Spec(doctorId);
            var appointments = await _uow.Repository<Appointment>().Get_All_With_Spec_Async(spec);

            // Group by pet owner and build patient summaries
            var patients = appointments
                .GroupBy(a => a.Pet_Owner_Id)
                .Select(g => new Patient_Summary_Dto
                {
                    Id = g.Key,
                    Full_Name = g.First().Pet_Owner.Full_Name,
                    Email = g.First().Pet_Owner.Email,
                    Phone_Number = g.First().Pet_Owner.PhoneNumber,
                    Profile_Photo = g.First().Pet_Owner.Profile_Photo,
                    Total_Appointments = g.Count()
                })
                .OrderBy(p => p.Full_Name)
                .ToList();

            return Service_Result<IReadOnlyList<Patient_Summary_Dto>>.Success(patients);
        }

    }

}