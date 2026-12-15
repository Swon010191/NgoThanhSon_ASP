using System.ComponentModel.DataAnnotations;

namespace Testing03_12_2026.Models
{
    public class Test_model
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int Price { get; set; }
    }
}
