using AutoMapper;
using Core.Dtos.Appointments;
using Core.Dtos.Common;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Helpers
{
    public class Appointment_Mapping_Profile : Profile
    {
        public Appointment_Mapping_Profile()
        {
            // Map Appointment -> Appointment_Response_Dto
            CreateMap<Appointment, Appointment_Response_Dto>()
                .ForMember(dest => dest.Pet_Owner, opt => opt.MapFrom(src => src.Pet_Owner))
                .ForMember(dest => dest.Vet, opt => opt.MapFrom(src => src.Vet));

            // Map base User -> User_Summary_Dto (Pet_Owner and Vet are subclasses of User)
            CreateMap<User, User_Summary_Dto>();
        }
    }
}
