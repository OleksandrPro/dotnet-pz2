using System.Collections.Generic;

namespace VetClinicApp.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }

        public virtual ICollection<Visit> Visits { get; set; }
    }
}
