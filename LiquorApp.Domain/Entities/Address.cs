namespace LiquorApp.Domain.Entities
{
    public class Address
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string? Province { get; set; }
        public string? Canton { get; set; }
        public string? District { get; set; }
        public string? WazeLink { get; set; }
        public bool IsCondo { get; set; }
    }
}
