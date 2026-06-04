namespace Core.Dtos.Comments
{
    public class Comment_Update_Dto
    {
        public string? Content { get; set; }
        public string? Photo { get; set; }
        public bool Remove_Photo { get; set; }
    }
}
