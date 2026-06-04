using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Marketplace
{
    /// <summary>
    /// Used internally by the service after the controller has uploaded the image
    /// and resolved the URL from IFile_Service. Pic_Url null = keep existing.
    /// </summary>
    public class Product_Update_Dto
    {
        [Required]
        public int Animal_Type_Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        public string? Pic_Url { get; set; }
    }
}
