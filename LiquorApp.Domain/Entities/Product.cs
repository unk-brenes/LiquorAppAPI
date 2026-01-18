using System.ComponentModel.DataAnnotations;

namespace LiquorApp.Domain.Entities
{
    public enum LiquorType
    {
        Beer,
        Tequila,
        Rum,
        Gin,
        Whisky,
        Digestive,
        Aguardiente,
        RedWine,
        WhiteWine,
        RoseWine,
        Champagne
    }

    public class Product
    {
        [Key]
        public int Id { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int WarehouseId { get; set; }
        public DateTime ArrivalDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public LiquorType LiquorType { get; set; }

        public void SetPrice()
        {
            Price = GetPredefinedPrice(LiquorType);
        }

        private decimal GetPredefinedPrice(LiquorType liquorType)
        {
            return liquorType switch
            {
                LiquorType.Beer => 1000m,
                LiquorType.Tequila => 2000m,
                LiquorType.Rum => 1500m,
                LiquorType.Gin => 1800m,
                LiquorType.Whisky => 2500m,
                LiquorType.Digestive => 1200m,
                LiquorType.Aguardiente => 1100m,
                LiquorType.RedWine => 1600m,
                LiquorType.WhiteWine => 1400m,
                LiquorType.RoseWine => 1300m,
                LiquorType.Champagne => 2200m,
                _ => 1000m // Default Price
            };
        }
    }
}
