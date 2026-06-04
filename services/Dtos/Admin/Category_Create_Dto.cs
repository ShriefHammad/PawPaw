using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Admin
{
    /// <summary>
    /// Used internally by the service after the controller has uploaded the image
    /// and resolved the URL from IFile_Service.
    /// </summary>
    public class Category_Create_Dto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public string? Pic_Url { get; set; }
    }
}
