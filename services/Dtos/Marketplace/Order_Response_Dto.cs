namespace Core.Dtos.Marketplace
{
    public class Order_Response_Dto
    {
        public int Order_Id { get; set; }
        public int Product_Id { get; set; }
        public string Product_Name { get; set; } = string.Empty;
        public string? Pic_Url { get; set; }
        public decimal Unit_Price { get; set; }
        public int Quantity { get; set; }
        public decimal Line_Total { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Created_At { get; set; }
    }
}
