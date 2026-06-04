namespace Core.Dtos.Marketplace
{
    public class Basket_Item_Response_Dto
    {
        public int Product_Id { get; set; }
        public string Product_Name { get; set; } = string.Empty;
        public string? Pic_Url { get; set; }
        public decimal Unit_Price { get; set; }
        public int Quantity { get; set; }
        public decimal Line_Total { get; set; }
        public DateTime Added_At { get; set; }
    }
}
