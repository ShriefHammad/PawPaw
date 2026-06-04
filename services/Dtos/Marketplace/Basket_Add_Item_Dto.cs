using System.ComponentModel.DataAnnotations;

namespace Core.Dtos.Marketplace
{
    public class Basket_Add_Item_Dto
    {
        [Required]
        public int Product_Id { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;
    }
}
