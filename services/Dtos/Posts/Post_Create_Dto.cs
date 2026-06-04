namespace Core.Dtos.Posts
{
    /// <summary>
    /// Used internally by the service after the controller has uploaded media
    /// and resolved the URLs from IFile_Service.
    /// </summary>
    public class Post_Create_Dto
    {
        public string? Content { get; set; }
        public string? Photo { get; set; }
        public string? Video { get; set; }
    }
}
