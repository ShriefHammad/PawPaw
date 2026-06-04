namespace Core.Dtos.Marketplace
{
    public class Animal_Type_Response_Dto
    {
        public int Animal_Type_Id { get; set; }
        public int Category_Id { get; set; }
        public string Category_Name { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Pic_Url { get; set; }
    }
}
