using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Marketplace
{
    public class Basket_Update_Item_Dto
    {
        [Required, Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
