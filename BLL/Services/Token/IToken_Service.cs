using DAL.Models;

namespace BLL.Services.Token
{
    public interface IToken_Service
    {
        Task<(string Token, DateTime Expires_At)> Create_Token_Async(User user);
    }
}
