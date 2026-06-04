namespace Core.Settings
{
    public class Jwt_Settings
    {
        public const string Section_Name = "Jwt";

        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string Secret_Key { get; set; } = string.Empty;
        public int Access_Token_Expiration_Minutes { get; set; } = 60;
    }
}
