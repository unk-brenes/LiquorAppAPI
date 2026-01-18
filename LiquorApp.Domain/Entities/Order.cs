using System.ComponentModel.DataAnnotations;

namespace LiquorApp.Domain.Entities
{
    public enum OrderStatus
    {
        InProcess,
        Invoiced,
        ReadyForDelivery,
        Delivered
    }

    public class Order
    {
        [Key]
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }

        // Calculates total cost based on subtotal (tax excluded)
        public void CalculateTotal()
        {
            decimal tax = 0.13m;
            Total = SubTotal; // SubTotal should already include quantity price
            Total += Total * tax; // Add tax to total
        }

        // Applies discounts based on the order amount
        public void ApplyDiscount()
        {
            decimal discount = 0;

            if (Total >= 400000)
            {
                discount = 0.06m;
            }
            else if (Total >= 300000)
            {
                discount = 0.05m;
            }
            else if (Total >= 200000)
            {
                discount = 0.04m;
            }
            else if (Total > 0)
            {
                discount = 0.03m;
            }

            decimal discountAmount = Total * discount;
            Total -= discountAmount;
        }
    }
}
