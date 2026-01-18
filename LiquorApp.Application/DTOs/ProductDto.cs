using LiquorApp.Domain.Entities;

namespace LiquorApp.Application.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int WarehouseId { get; set; }
        public DateTime ArrivalDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public LiquorType LiquorType { get; set; }
        public string LiquorTypeName => LiquorType.ToString();
    }
}
