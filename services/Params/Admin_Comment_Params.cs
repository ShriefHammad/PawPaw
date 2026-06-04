namespace Core.Params
{
    public class Admin_Comment_Params
    {
        private const int Max_Page_Size = 50;
        private int _page_size = 10;

        public int Page_Index { get; set; } = 1;

        public int Page_Size
        {
            get => _page_size;
            set => _page_size = value > Max_Page_Size ? Max_Page_Size : (value < 1 ? 1 : value);
        }

        public int? Post_Id { get; set; }

        public string? User_Id { get; set; }

        public bool Include_Deleted { get; set; } = false;
    }
}
