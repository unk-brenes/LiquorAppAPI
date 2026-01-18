using System.ComponentModel.DataAnnotations;

namespace LiquorApp.Domain.Entities
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string? SecondLastName { get; set; }
        public decimal TotalPurchaseHistory { get; set; }
        public decimal LastYearPurchaseAmount { get; set; }
        public decimal Last6MonthsPurchaseAmount { get; set; }
    }
}
