using BLL.Services.Token;
using Core.Constants;
using Core.Dtos.Auth;
using Core.Result;
using DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace BLL.Services.Auth
{
    public class Auth_Service : IAuth_Service
    {
        private readonly UserManager<User> _user_Manager;
        private readonly SignInManager<User> _sign_In_Manager;
        private readonly IToken_Service _token_Service;

        public Auth_Service(
            UserManager<User> user_Manager,
            SignInManager<User> sign_In_Manager,
            IToken_Service token_Service)
        {
            _user_Manager = user_Manager;
            _sign_In_Manager = sign_In_Manager;
            _token_Service = token_Service;
        }

        public async Task<Service_Result<Auth_Response_Dto>> Register_Pet_Owner_Async(Register_Pet_Owner_Dto dto)
        {
            var conflict = await Check_Existing_User_Async(dto.Email, dto.User_Name);
            if (conflict is not null)
                return Service_Result<Auth_Response_Dto>.Failure(conflict, 409);

            var pet_Owner = new Pet_Owner
            {
                Full_Name = dto.Full_Name,
                UserName = dto.User_Name,
                Email = dto.Email,
                PhoneNumber = dto.Phone_Number,
                Profile_Photo = dto.Profile_Photo
            };

            var create_Result = await _user_Manager.CreateAsync(pet_Owner, dto.Password);
            if (!create_Result.Succeeded)
                return Service_Result<Auth_Response_Dto>.Failure(
                    create_Result.Errors.Select(e => e.Description), 400);

            await _user_Manager.AddToRoleAsync(pet_Owner, Roles_Constants.User);

            var response = await Build_Auth_Response_Async(pet_Owner);
            return Service_Result<Auth_Response_Dto>.Success(response, 201);
        }

        public async Task<Service_Result<Auth_Response_Dto>> Register_Doctor_Async(Register_Doctor_Dto dto)
        {
            var conflict = await Check_Existing_User_Async(dto.Email, dto.User_Name);
            if (conflict is not null)
                return Service_Result<Auth_Response_Dto>.Failure(conflict, 409);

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
                return Service_Result<Auth_Response_Dto>.Failure(
                    create_Result.Errors.Select(e => e.Description), 400);

            await _user_Manager.AddToRoleAsync(vet, Roles_Constants.User);

            var response = await Build_Auth_Response_Async(vet);
            return Service_Result<Auth_Response_Dto>.Success(response, 201);
        }

        public async Task<Service_Result<Auth_Response_Dto>> Login_Async(Login_Dto dto)
        {
            var user = await _user_Manager.FindByEmailAsync(dto.Email);
            if (user is null || user.Is_Deleted)
                return Service_Result<Auth_Response_Dto>.Failure("Invalid email or password.", 401);

            var sign_In_Result = await _sign_In_Manager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: false);
            if (!sign_In_Result.Succeeded)
                return Service_Result<Auth_Response_Dto>.Failure("Invalid email or password.", 401);

            var response = await Build_Auth_Response_Async(user);
            return Service_Result<Auth_Response_Dto>.Success(response, 200);
        }

        private async Task<string?> Check_Existing_User_Async(string email, string user_Name)
        {
            if (await _user_Manager.FindByEmailAsync(email) is not null)
                return "A user with this email already exists.";

            if (await _user_Manager.FindByNameAsync(user_Name) is not null)
                return "A user with this username already exists.";

            return null;
        }

        private async Task<Auth_Response_Dto> Build_Auth_Response_Async(User user)
        {
            var roles = await _user_Manager.GetRolesAsync(user);
            var (token, expires_At) = await _token_Service.Create_Token_Async(user);

            return new Auth_Response_Dto
            {
                User_Id = user.Id,
                User_Name = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Full_Name = user.Full_Name,
                Roles = roles.ToList(),
                User_Type = user switch
                {
                    Vet => "Vet",
                    Pet_Owner => "Pet_Owner",
                    _ => "User"
                },
                Token = token,
                Expires_At = expires_At
            };
        }
    }
}
