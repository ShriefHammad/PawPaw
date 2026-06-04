namespace Core.Params
{
    public class Admin_User_Params
    {
        private const int Max_Page_Size = 50;
        private int _page_size = 10;

        public int Page_Index { get; set; } = 1;

        public int Page_Size
        {
            get => _page_size;
            set => _page_size = value > Max_Page_Size ? Max_Page_Size : (value < 1 ? 1 : value);
        }

        /// <summary>Search by username, email, or full name.</summary>
        public string? Search { get; set; }

        /// <summary>Filter by role: "Admin" or "User".</summary>
        public string? Role { get; set; }

        /// <summary>Filter by user type: "Vet", "Pet_Owner", "User".</summary>
        public string? User_Type { get; set; }

        /// <summary>Include soft-deleted users in the result.</summary>
        public bool Include_Deleted { get; set; } = false;
    }
}
