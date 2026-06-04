using Core.Dtos.Appointments;
using Core.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Core.Interfaces
{
    public interface IAppointment_Service
    {
        Task<Service_Result<IReadOnlyList<Appointment_Response_Dto>>> Get_My_AppointmentsAsync(string currentUserId);
        Task<Service_Result<IReadOnlyList<Appointment_Response_Dto>>> Get_Appointments_For_VetAsync(string vetId, string currentUserId, string currentUserRole);
        Task<Service_Result<Appointment_Response_Dto>> Create_Async(Create_Appointment_Dto dto, string currentUserId);
        Task<Service_Result<Appointment_Response_Dto>> Update_Status_Async(int appointmentId, Update_Appointment_Status_Dto dto, string currentUserId, string currentUserRole);
        Task<Service_Result<bool>> Cancel_Async(int appointmentId, string currentUserId, string currentUserRole);
        Task<Service_Result<IReadOnlyList<Patient_Summary_Dto>>> Get_My_PatientsAsync(string doctorId);
    }
}
