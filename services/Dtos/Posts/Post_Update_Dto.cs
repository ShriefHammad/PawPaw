namespace Core.Dtos.Posts
{
    public class Post_Update_Dto
    {
        public string? Content { get; set; }
        public string? Photo { get; set; }
        public string? Video { get; set; }

        /// <summary>If true, removes the existing photo even when a new one isn't provided.</summary>
        public bool Remove_Photo { get; set; }

        /// <summary>If true, removes the existing video even when a new one isn't provided.</summary>
        public bool Remove_Video { get; set; }
    }
}
