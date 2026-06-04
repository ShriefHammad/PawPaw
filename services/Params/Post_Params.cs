namespace Core.Params
{
    public class Post_Params
    {
        private const int Max_Page_Size = 50;
        private int _page_size = 10;

        public int Page_Index { get; set; } = 1;

        public int Page_Size
        {
            get => _page_size;
            set => _page_size = value > Max_Page_Size ? Max_Page_Size : value;
        }

        /// <summary>Optional filter \u2014 only return posts authored by this user.</summary>
        public string? User_Id { get; set; }
    }
}
