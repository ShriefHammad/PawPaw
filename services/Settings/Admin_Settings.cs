namespace Core.Settings
{
    public class Admin_Settings
    {
        public const string Section_Name = "Admin";

        public string Email { get; set; } = string.Empty;
        public string User_Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Full_Name { get; set; } = string.Empty;
        public string Phone_Number { get; set; } = string.Empty;
    }
}
