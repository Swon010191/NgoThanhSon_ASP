using System.ComponentModel.DataAnnotations;

namespace Temp1.Models
{
    public class Concac
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int Price { get; set; }
    }
}
