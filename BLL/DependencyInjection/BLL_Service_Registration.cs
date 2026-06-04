using AutoMapper;
using BLL.Helpers;
using BLL.Services.Admin;
using BLL.Services.AI;
using BLL.Services.Appointments;
using BLL.Services.Auth;
using BLL.Services.Comments;
using BLL.Services.Doctors;
using BLL.Services.Files;
using BLL.Services.Likes;
using BLL.Services.Marketplace;
using BLL.Services.Pets;
using BLL.Services.Posts;
using BLL.Services.StrayPets;
using BLL.Services.Token;
using Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace BLL.DependencyInjection
{
    public static class BLL_Service_Registration
    {
        public static IServiceCollection Add_BLL_Services(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<Doctor_Mapping_Profile>();
                cfg.AddProfile<Social_Mapping_Profile>();
                cfg.AddProfile<Marketplace_Mapping_Profile>();
                cfg.AddProfile<Admin_Mapping_Profile>();
                cfg.AddProfile<Appointment_Mapping_Profile>();
            });

            services.AddScoped<IToken_Service, Token_Service>();
            services.AddScoped<IAuth_Service, Auth_Service>();
            services.AddScoped<IDoctorService, DoctorService>();

            services.AddScoped<IFile_Service, File_Service>();
            services.AddScoped<IPost_Service, Post_Service>();
            services.AddScoped<IComment_Service, Comment_Service>();
            services.AddScoped<IPost_Like_Service, Post_Like_Service>();
            services.AddScoped<IComment_Like_Service, Comment_Like_Service>();

            services.AddScoped<ICategory_Service, Category_Service>();
            services.AddScoped<IAnimal_Type_Service, Animal_Type_Service>();
            services.AddScoped<IProduct_Service, Product_Service>();
            services.AddScoped<IBasket_Service, Basket_Service>();
            services.AddScoped<IOrder_Service, Order_Service>();

            services.AddScoped<IAdmin_User_Service, Admin_User_Service>();
            services.AddScoped<IAdmin_Category_Service, Admin_Category_Service>();
            services.AddScoped<IAdmin_Order_Service, Admin_Order_Service>();

            services.AddScoped<IAppointment_Service, Appointment_Service>();


            services.AddHttpClient<IAIService, AIService>();
            services.AddScoped<IAIService, AIService>();

            services.AddScoped<IStrayPet_Service, StrayPet_Service>();

            services.AddScoped<IPetService, Pet_Service>();


            return services;
        }
    }
}
