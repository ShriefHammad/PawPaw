using AutoMapper;
using Core.Dtos.Doctors;
using DAL.Models;

namespace BLL.Helpers
{
    public class Doctor_Mapping_Profile : Profile
    {
        public Doctor_Mapping_Profile()
        {
            CreateMap<Vet_Availability, Vet_Availability_Response_Dto>()
                .ForMember(d => d.Start_Time,
                    o => o.MapFrom(s => s.Start_Time.ToString(@"hh\:mm")))
                .ForMember(d => d.End_Time,
                    o => o.MapFrom(s => s.End_Time.ToString(@"hh\:mm")));

            CreateMap<Vet, Doctor_Response_Dto>()
                .ForMember(d => d.Id,
                    o => o.MapFrom(s => s.Id))
                .ForMember(d => d.Average_Rating,
                    o => o.MapFrom(s =>
                        s.Vet_Ratings_Received != null && s.Vet_Ratings_Received.Any()
                            ? (double?)Math.Round(s.Vet_Ratings_Received.Average(r => r.Rating), 1)
                            : null))
                .ForMember(d => d.Working_Hours,
                    o => o.MapFrom(s =>
                        s.Vet_Availabilities
                         .Where(a => !a.Is_Deleted)
                         .ToList()));
        }
    }
}
