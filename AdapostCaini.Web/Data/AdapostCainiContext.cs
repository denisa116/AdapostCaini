using Microsoft.EntityFrameworkCore;
using AdapostCaini.Web.Models;

namespace AdapostCaini.Web.Data
{
    public class AdapostCainiContext : DbContext
    {
        public AdapostCainiContext(DbContextOptions<AdapostCainiContext> options)
            : base(options)
        {
        }

        public DbSet<Dog> Dog { get; set; }
        public DbSet<Breed> Breed { get; set; }
        public DbSet<Cage> Cage { get; set; }
        public DbSet<Adopter> Adopter { get; set; }
        public DbSet<Adoption> Adoption { get; set; }
        public DbSet<MedicalRecord> MedicalRecord { get; set; }
    }
}
