using System.Data.Entity;

namespace VetClinicApp.Models
{
    public class VetClinicContext : DbContext
    {
        public VetClinicContext()
            : base("VetClinicDb")
        {
        }

        public DbSet<Animal> Animals { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Visit> Visits { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Visit>()
                .HasRequired(v => v.Animal)
                .WithMany(a => a.Visits)
                .HasForeignKey(v => v.AnimalId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Visit>()
                .HasRequired(v => v.Doctor)
                .WithMany(d => d.Visits)
                .HasForeignKey(v => v.DoctorId)
                .WillCascadeOnDelete(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}
