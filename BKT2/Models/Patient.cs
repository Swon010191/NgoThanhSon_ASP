using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BKT2.Models
{
    public class Patient
    {
        [Key]
        public int PatientID { get; set; }
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(10)]
        public string Phone { get; set; }
        public string Address { get; set; }
        
        public int DoctorID { get; set; }
        public Doctor? Doctor { get; set; }
        
    }
}
