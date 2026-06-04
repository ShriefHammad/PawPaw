using AutoMapper;
using Core.Dtos.Marketplace;
using DAL.Models;

namespace BLL.Helpers
{
    public class Marketplace_Mapping_Profile : Profile
    {
        public Marketplace_Mapping_Profile()
        {
            CreateMap<Category, Category_Response_Dto>();

            CreateMap<Animal_Type, Animal_Type_Response_Dto>()
                .ForMember(d => d.Category_Name,
                    o => o.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty));

            CreateMap<Product, Product_Response_Dto>()
                .ForMember(d => d.Animal_Type_Name,
                    o => o.MapFrom(s => s.Animal_Type != null ? s.Animal_Type.Name : string.Empty))
                .ForMember(d => d.Category_Id,
                    o => o.MapFrom(s => s.Animal_Type != null ? s.Animal_Type.Category_Id : 0))
                .ForMember(d => d.Category_Name,
                    o => o.MapFrom(s =>
                        s.Animal_Type != null && s.Animal_Type.Category != null
                            ? s.Animal_Type.Category.Name
                            : string.Empty))
                .ForMember(d => d.Seller, o => o.MapFrom(s => s.Seller));

            CreateMap<Basket, Basket_Item_Response_Dto>()
                .ForMember(d => d.Product_Name,
                    o => o.MapFrom(s => s.Product != null ? s.Product.Name : string.Empty))
                .ForMember(d => d.Pic_Url,
                    o => o.MapFrom(s => s.Product != null ? s.Product.Pic_Url : null))
                .ForMember(d => d.Unit_Price,
                    o => o.MapFrom(s => s.Product != null ? s.Product.Price : 0m))
                .ForMember(d => d.Line_Total,
                    o => o.MapFrom(s => (s.Product != null ? s.Product.Price : 0m) * s.Quantity));

            CreateMap<Order, Order_Response_Dto>()
                .ForMember(d => d.Product_Name,
                    o => o.MapFrom(s => s.Product != null ? s.Product.Name : string.Empty))
                .ForMember(d => d.Pic_Url,
                    o => o.MapFrom(s => s.Product != null ? s.Product.Pic_Url : null))
                .ForMember(d => d.Unit_Price,
                    o => o.MapFrom(s => s.Product != null ? s.Product.Price : 0m))
                .ForMember(d => d.Line_Total,
                    o => o.MapFrom(s => (s.Product != null ? s.Product.Price : 0m) * s.Quantity));
        }
    }
}
