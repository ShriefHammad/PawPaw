using Core.Settings;
using DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BLL.Services.Token
{
    public class Token_Service : IToken_Service
    {
        private readonly Jwt_Settings _jwt_Settings;
        private readonly UserManager<User> _user_Manager;

        public Token_Service(IOptions<Jwt_Settings> jwt_Options, UserManager<User> user_Manager)
        {
            _jwt_Settings = jwt_Options.Value;
            _user_Manager = user_Manager;
        }

        public async Task<(string Token, DateTime Expires_At)> Create_Token_Async(User user)
        {
            var roles = await _user_Manager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName ?? string.Empty),
                new("Full_Name", user.Full_Name),
                new("User_Type", Resolve_User_Type(user))
            };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt_Settings.Secret_Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(_jwt_Settings.Access_Token_Expiration_Minutes);

            var token = new JwtSecurityToken(
                issuer: _jwt_Settings.Issuer,
                audience: _jwt_Settings.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }

        private static string Resolve_User_Type(User user) => user switch
        {
            Vet => "Vet",
            Pet_Owner => "Pet_Owner",
            _ => "User"
        };
    }
}
