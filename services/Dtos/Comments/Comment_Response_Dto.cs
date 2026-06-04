using Core.Dtos.Common;

namespace Core.Dtos.Comments
{
    public class Comment_Response_Dto
    {
        public int Comment_Id { get; set; }
        public int Post_Id { get; set; }
        public string? Content { get; set; }
        public string? Photo { get; set; }
        public DateTime Created_At { get; set; }
        public int Likes_Count { get; set; }
        public bool Is_Liked_By_Current_User { get; set; }
        public User_Summary_Dto Author { get; set; } = new();
    }
}
