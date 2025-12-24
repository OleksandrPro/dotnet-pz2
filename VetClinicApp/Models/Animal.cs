using System.Collections.Generic;

namespace VetClinicApp.Models
{
    public class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public int Age { get; set; }

        public virtual ICollection<Visit> Visits { get; set; }
    }
}

