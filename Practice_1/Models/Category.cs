using System.ComponentModel.DataAnnotations;

namespace Practice_1.Models
{
    public class Category
    {
        public int ID { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters long.")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        //Navigation property for related products
        public List<Product>? Products { get; set; }
    }
}
