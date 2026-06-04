namespace Core.Dtos.Auth
{
    public class Auth_Response_Dto
    {
        public string User_Id { get; set; } = string.Empty;
        public string User_Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Full_Name { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public string User_Type { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime Expires_At { get; set; }
    }
}
