using Microsoft.EntityFrameworkCore;
namespace WebTask.Data

{
    public class AppDBContext: DbContext
    {
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=AppointmentSystem; Integrated Security=True;Connect Timeout=30;Encrypt=True;" +
                "Trust Server Certificate=True;");
        }
    }
}
