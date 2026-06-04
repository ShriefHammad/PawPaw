namespace Core.Dtos.Marketplace
{
    public class Category_Response_Dto
    {
        public int Category_Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Pic_Url { get; set; }
    }
}
