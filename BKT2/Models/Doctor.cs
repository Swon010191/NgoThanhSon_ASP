using System.ComponentModel.DataAnnotations;

namespace BKT2.Models
{
    public class Doctor
    {
        [Key] 
        public int DoctorID { get; set; }
        [StringLength(100)]
        public string Name { get; set; }
        public string Specialty { get; set; }
        public int Experience  { get; set; }

        public List<Patient>? Patients { get; set; }


    }
}
