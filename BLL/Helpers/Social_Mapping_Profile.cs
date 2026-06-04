using AutoMapper;
using Core.Dtos.Comments;
using Core.Dtos.Common;
using Core.Dtos.Pets;
using Core.Dtos.Posts;
using Core.Dtos.StrayPets;
using DAL.Models;

namespace BLL.Helpers
{
    public class Social_Mapping_Profile : Profile
    {
        public Social_Mapping_Profile()
        {
            CreateMap<User, User_Summary_Dto>()
                .ForMember(d => d.User_Id, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.Full_Name, o => o.MapFrom(s => s.Full_Name))
                .ForMember(d => d.Profile_Photo, o => o.MapFrom(s => s.Profile_Photo));

            CreateMap<Post, Post_Response_Dto>()
                .ForMember(d => d.Post_Id, o => o.MapFrom(s => s.Post_Id))
                .ForMember(d => d.Likes_Count,
                    o => o.MapFrom(s => s.Post_Likes.Count(l => !l.Is_Deleted)))
                .ForMember(d => d.Comments_Count,
                    o => o.MapFrom(s => s.Comments.Count(c => !c.Is_Deleted)))
                .ForMember(d => d.Author, o => o.MapFrom(s => s.User))
                .ForMember(d => d.Is_Liked_By_Current_User, o => o.Ignore());

            CreateMap<Comment, Comment_Response_Dto>()
                .ForMember(d => d.Comment_Id, o => o.MapFrom(s => s.Comment_Id))
                .ForMember(d => d.Likes_Count,
                    o => o.MapFrom(s => s.Comment_Likes.Count(l => !l.Is_Deleted)))
                .ForMember(d => d.Author, o => o.MapFrom(s => s.User))
                .ForMember(d => d.Is_Liked_By_Current_User, o => o.Ignore());

            CreateMap<Post_Like, User_Summary_Dto>()
                .ForMember(d => d.User_Id, o => o.MapFrom(s => s.User_Id))
                .ForMember(d => d.Full_Name,
                    o => o.MapFrom(s => s.User != null ? s.User.Full_Name : string.Empty))
                .ForMember(d => d.Profile_Photo,
                    o => o.MapFrom(s => s.User != null ? s.User.Profile_Photo : null));

            CreateMap<Comment_Like, User_Summary_Dto>()
                .ForMember(d => d.User_Id, o => o.MapFrom(s => s.User_Id))
                .ForMember(d => d.Full_Name,
                    o => o.MapFrom(s => s.User != null ? s.User.Full_Name : string.Empty))
                .ForMember(d => d.Profile_Photo,
                    o => o.MapFrom(s => s.User != null ? s.User.Profile_Photo : null));


            CreateMap<StrayPet, StrayPet_Response_Dto>();

            CreateMap<Pet, Pet_Response_Dto>();

        }
    }
}
