using AutoMapper;
using BLL.Specifications.Admin;
using Core.Constants;
using Core.Dtos.Admin;
using Core.Dtos.Common;
using Core.Interfaces;
using Core.Params;
using Core.Result;
using DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services.Admin
{
    public class Admin_User_Service : IAdmin_User_Service
    {
        private readonly UserManager<User> _user_Manager;
        private readonly RoleManager<IdentityRole> _role_Manager;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public Admin_User_Service(
            UserManager<User> user_Manager,
            RoleManager<IdentityRole> role_Manager,
            IUnitOfWork uow,
            IMapper mapper)
        {
            _user_Manager = user_Manager;
            _role_Manager = role_Manager;
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<Paginated_Result<Admin_User_Response_Dto>> Get_All_Async(Admin_User_Params @params)
        {
            IQueryable<User> query = _user_Manager.Users;

            if (!@params.Include_Deleted)
                query = query.Where(u => !u.Is_Deleted);

            if (!string.IsNullOrEmpty(@params.Search))
            {
                var search = @params.Search.ToLower();
                query = query.Where(u =>
                    (u.UserName != null && u.UserName.ToLower().Contains(search)) ||
                    (u.Email != null && u.Email.ToLower().Contains(search)) ||
                    u.Full_Name.ToLower().Contains(search));
            }

            // Filter by user type using id-membership (TPT inheritance)
            if (@params.User_Type == "Vet")
            {
                var vet_ids = (await _uow.Repository<Vet>().Get_All_Async()).Select(v => v.Id).ToList();
                query = query.Where(u => vet_ids.Contains(u.Id));
            }
            else if (@params.User_Type == "Pet_Owner")
            {
                var po_ids = (await _uow.Repository<Pet_Owner>().Get_All_Async()).Select(p => p.Id).ToList();
                query = query.Where(u => po_ids.Contains(u.Id));
            }

            // Filter by role
            if (!string.IsNullOrEmpty(@params.Role))
            {
                if (!await _role_Manager.RoleExistsAsync(@params.Role))
                {
                    return Empty_Page(@params);
                }

                var role_users = await _user_Manager.GetUsersInRoleAsync(@params.Role);
                var role_ids = role_users.Select(u => u.Id).ToList();
                query = query.Where(u => role_ids.Contains(u.Id));
            }

            var total = await query.CountAsync();

            var users = await query
                .OrderBy(u => u.UserName)
                .Skip((@params.Page_Index - 1) * @params.Page_Size)
                .Take(@params.Page_Size)
                .ToListAsync();

            var data = new List<Admin_User_Response_Dto>(users.Count);
            foreach (var user in users)
                data.Add(await Build_Response_Async(user));

            return new Paginated_Result<Admin_User_Response_Dto>
            {
                Total_Count = total,
                Page_Index = @params.Page_Index,
                Page_Size = @params.Page_Size,
                Data = data
            };
        }

        public async Task<Service_Result<Admin_User_Response_Dto>> Get_By_Id_Async(string id)
        {
            var user = await _user_Manager.FindByIdAsync(id);
            if (user is null)
                return Service_Result<Admin_User_Response_Dto>.Failure("User not found.", 404);

            return Service_Result<Admin_User_Response_Dto>.Success(await Build_Response_Async(user));
        }

        public async Task<Service_Result<Admin_User_Response_Dto>> Update_Async(string id, Admin_User_Update_Dto dto)
        {
            var user = await _user_Manager.FindByIdAsync(id);
            if (user is null)
                return Service_Result<Admin_User_Response_Dto>.Failure("User not found.", 404);

            if (dto.Full_Name is not null) user.Full_Name = dto.Full_Name;
            if (dto.Email is not null)
            {
                user.Email = dto.Email;
                user.NormalizedEmail = _user_Manager.NormalizeEmail(dto.Email);
            }
            if (dto.Phone_Number is not null) user.PhoneNumber = dto.Phone_Number;
            if (dto.Profile_Photo is not null) user.Profile_Photo = dto.Profile_Photo;

            var update_Result = await _user_Manager.UpdateAsync(user);
            if (!update_Result.Succeeded)
                return Service_Result<Admin_User_Response_Dto>.Failure(
                    update_Result.Errors.Select(e => e.Description), 400);

            // Vet-specific fields (only applied if user is actually a Vet)
            if (dto.Specialization is not null || dto.CV is not null)
            {
                var vet = await _uow.Repository<Vet>()
                    .Get_By_Id_With_Spec_Async(new Vet_By_User_Id_Spec(id));
                if (vet is not null)
                {
                    if (dto.Specialization is not null) vet.Specialization = dto.Specialization;
                    if (dto.CV is not null) vet.CV = dto.CV;
                    _uow.Repository<Vet>().Update(vet);
                    await _uow.Complete_Async();
                }
            }

            var refreshed = await _user_Manager.FindByIdAsync(id);
            return Service_Result<Admin_User_Response_Dto>.Success(await Build_Response_Async(refreshed!));
        }

        public async Task<Service_Result<bool>> Delete_Async(string id, string acting_admin_id)
        {
            if (id == acting_admin_id)
                return Service_Result<bool>.Failure("You cannot delete your own admin account.", 400);

            var user = await _user_Manager.FindByIdAsync(id);
            if (user is null)
                return Service_Result<bool>.Failure("User not found.", 404);

            if (user.Is_Deleted)
                return Service_Result<bool>.Failure("User is already deleted.", 400);

            user.Is_Deleted = true;
            var update_Result = await _user_Manager.UpdateAsync(user);
            if (!update_Result.Succeeded)
                return Service_Result<bool>.Failure(
                    update_Result.Errors.Select(e => e.Description), 400);

            // Cascade soft-delete to Vet record if applicable
            var vet = await _uow.Repository<Vet>()
                .Get_By_Id_With_Spec_Async(new Vet_By_User_Id_Spec(id));
            if (vet is not null && !vet.Is_Deleted)
            {
                vet.Is_Deleted = true;
                _uow.Repository<Vet>().Update(vet);
                await _uow.Complete_Async();
            }

            return Service_Result<bool>.Success(true);
        }

        public async Task<Service_Result<bool>> Ban_Async(string id, string acting_admin_id)
        {
            if (id == acting_admin_id)
                return Service_Result<bool>.Failure("You cannot ban your own admin account.", 400);

            var user = await _user_Manager.FindByIdAsync(id);
            if (user is null)
                return Service_Result<bool>.Failure("User not found.", 404);

            await _user_Manager.SetLockoutEnabledAsync(user, true);
            var lock_Result = await _user_Manager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            if (!lock_Result.Succeeded)
                return Service_Result<bool>.Failure(
                    lock_Result.Errors.Select(e => e.Description), 400);

            return Service_Result<bool>.Success(true);
        }

        public async Task<Service_Result<bool>> Unban_Async(string id)
        {
            var user = await _user_Manager.FindByIdAsync(id);
            if (user is null)
                return Service_Result<bool>.Failure("User not found.", 404);

            var unlock_Result = await _user_Manager.SetLockoutEndDateAsync(user, null);
            if (!unlock_Result.Succeeded)
                return Service_Result<bool>.Failure(
                    unlock_Result.Errors.Select(e => e.Description), 400);

            return Service_Result<bool>.Success(true);
        }

        public async Task<Service_Result<Admin_User_Response_Dto>> Change_Role_Async(
            string id, Admin_User_Role_Update_Dto dto, string acting_admin_id)
        {
            if (dto.Role != Roles_Constants.Admin && dto.Role != Roles_Constants.User)
                return Service_Result<Admin_User_Response_Dto>.Failure(
                    $"Invalid role. Allowed: {Roles_Constants.Admin}, {Roles_Constants.User}.", 400);

            if (id == acting_admin_id && dto.Role != Roles_Constants.Admin)
                return Service_Result<Admin_User_Response_Dto>.Failure(
                    "You cannot demote your own admin account.", 400);

            var user = await _user_Manager.FindByIdAsync(id);
            if (user is null)
                return Service_Result<Admin_User_Response_Dto>.Failure("User not found.", 404);

            var current_Roles = await _user_Manager.GetRolesAsync(user);
            if (current_Roles.Count > 0)
            {
                var remove_Result = await _user_Manager.RemoveFromRolesAsync(user, current_Roles);
                if (!remove_Result.Succeeded)
                    return Service_Result<Admin_User_Response_Dto>.Failure(
                        remove_Result.Errors.Select(e => e.Description), 400);
            }

            var add_Result = await _user_Manager.AddToRoleAsync(user, dto.Role);
            if (!add_Result.Succeeded)
                return Service_Result<Admin_User_Response_Dto>.Failure(
                    add_Result.Errors.Select(e => e.Description), 400);

            return Service_Result<Admin_User_Response_Dto>.Success(await Build_Response_Async(user));
        }

        private async Task<Admin_User_Response_Dto> Build_Response_Async(User user)
        {
            var dto = _mapper.Map<Admin_User_Response_Dto>(user);

            var roles = await _user_Manager.GetRolesAsync(user);
            dto.Roles = roles.ToList();
            dto.Is_Locked = await _user_Manager.IsLockedOutAsync(user);

            // TPT type detection
            var vet = await _uow.Repository<Vet>()
                .Get_By_Id_With_Spec_Async(new Vet_By_User_Id_Spec(user.Id));
            if (vet is not null)
            {
                dto.User_Type = "Vet";
                dto.Specialization = vet.Specialization;
                dto.CV = vet.CV;
            }
            else
            {
                var pet_Owner = await _uow.Repository<Pet_Owner>()
                    .Get_By_Id_With_Spec_Async(new Pet_Owner_By_User_Id_Spec(user.Id));
                dto.User_Type = pet_Owner is not null ? "Pet_Owner" : "User";
            }

            return dto;
        }

        private static Paginated_Result<Admin_User_Response_Dto> Empty_Page(Admin_User_Params @params)
            => new()
            {
                Total_Count = 0,
                Page_Index = @params.Page_Index,
                Page_Size = @params.Page_Size,
                Data = new List<Admin_User_Response_Dto>()
            };
    }
}
