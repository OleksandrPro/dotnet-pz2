using System;

namespace VetClinicApp.Models
{
    public class Visit
    {
        public int Id { get; set; }
        public DateTime VisitDate { get; set; }
        public int AnimalId { get; set; }
        public int DoctorId { get; set; }
        public string Diagnosis { get; set; }
        public decimal Price { get; set; }

        public virtual Animal Animal { get; set; }
        public virtual Doctor Doctor { get; set; }
    }
}
