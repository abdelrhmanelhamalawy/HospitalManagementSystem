using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalMS.Models
{
    public class Appoinments
    {
        public int Id { get; set; }
        public string Name  { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        [ForeignKey(nameof(DoctorId))]
        public Doctors doctors { get; set; }
        public int DoctorId { get; set; }
    }
}
