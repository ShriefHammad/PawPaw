using AutoMapper;
using Core.Dtos.Admin;
using DAL.Models;

namespace BLL.Helpers
{
    public class Admin_Mapping_Profile : Profile
    {
        public Admin_Mapping_Profile()
        {
            // Note: Roles, Is_Locked, User_Type, Specialization, CV are populated manually by Admin_User_Service.
            CreateMap<User, Admin_User_Response_Dto>()
                .ForMember(d => d.User_Id, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.User_Name, o => o.MapFrom(s => s.UserName ?? string.Empty))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.Email))
                .ForMember(d => d.Phone_Number, o => o.MapFrom(s => s.PhoneNumber))
                .ForMember(d => d.Lockout_End, o => o.MapFrom(s => s.LockoutEnd))
                .ForMember(d => d.Is_Locked, o => o.Ignore())
                .ForMember(d => d.User_Type, o => o.Ignore())
                .ForMember(d => d.Roles, o => o.Ignore())
                .ForMember(d => d.Specialization, o => o.Ignore())
                .ForMember(d => d.CV, o => o.Ignore());

            CreateMap<Order, Admin_Order_Response_Dto>()
                .ForMember(d => d.Product_Name,
                    o => o.MapFrom(s => s.Product != null ? s.Product.Name : string.Empty))
                .ForMember(d => d.Pic_Url,
                    o => o.MapFrom(s => s.Product != null ? s.Product.Pic_Url : null))
                .ForMember(d => d.Unit_Price,
                    o => o.MapFrom(s => s.Product != null ? s.Product.Price : 0m))
                .ForMember(d => d.Line_Total,
                    o => o.MapFrom(s => (s.Product != null ? s.Product.Price : 0m) * s.Quantity))
                .ForMember(d => d.Buyer, o => o.MapFrom(s => s.User));
        }
    }
}
