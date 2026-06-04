using Core.Dtos.Common;

namespace Core.Dtos.Admin
{
    /// <summary>Admin view of an order — adds buyer info to the standard order response.</summary>
    public class Admin_Order_Response_Dto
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

        public User_Summary_Dto Buyer { get; set; } = new();
    }
}
