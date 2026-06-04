namespace Core.Dtos.Admin
{
    public class Admin_User_Response_Dto
    {
        public string User_Id { get; set; } = string.Empty;
        public string User_Name { get; set; } = string.Empty;
        public string Full_Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone_Number { get; set; }
        public string? Profile_Photo { get; set; }
        public bool Is_Deleted { get; set; }
        public bool Is_Locked { get; set; }
        public DateTimeOffset? Lockout_End { get; set; }
        public string User_Type { get; set; } = "User";
        public IReadOnlyList<string> Roles { get; set; } = new List<string>();

        // Vet-only fields (null for non-vets)
        public string? Specialization { get; set; }
        public string? CV { get; set; }
    }
}
