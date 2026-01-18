using LiquorApp.Domain.Entities;

namespace LiquorApp.Application.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public OrderStatus Status { get; set; }
        public string StatusName => Status.ToString();
        public DateTime OrderDate { get; set; }
    }
}
