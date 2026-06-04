using Core.Dtos.Common;

namespace Core.Dtos.Marketplace
{
    public class Product_Response_Dto
    {
        public int Product_Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? Pic_Url { get; set; }

        public int Animal_Type_Id { get; set; }
        public string Animal_Type_Name { get; set; } = string.Empty;

        public int Category_Id { get; set; }
        public string Category_Name { get; set; } = string.Empty;

        public User_Summary_Dto Seller { get; set; } = new();
    }
}
