namespace Core.Dtos.Marketplace
{
    public class Basket_Response_Dto
    {
        public string User_Id { get; set; } = string.Empty;
        public IReadOnlyList<Basket_Item_Response_Dto> Items { get; set; }
            = new List<Basket_Item_Response_Dto>();
        public int Total_Items { get; set; }
        public decimal Total_Price { get; set; }
    }
}
