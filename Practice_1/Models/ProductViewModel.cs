namespace Practice_1.Models
{
    public class ProductViewModel
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int CategoryID { get; set; }
        public string? CategoryName { get; set; }
    }
}
