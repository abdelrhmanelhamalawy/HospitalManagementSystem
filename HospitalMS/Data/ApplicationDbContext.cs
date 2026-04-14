using System.Data;
using HospitalMS.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Doctors> Doctors {  get; set; }
        public DbSet<Appoinments> Appoinments   {  get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog= HospitalSystem;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        }

    }
}
