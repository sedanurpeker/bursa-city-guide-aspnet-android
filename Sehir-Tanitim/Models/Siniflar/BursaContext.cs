using System.Data.Entity;

namespace Sehir_Tanitim.Models.Siniflar
{
    public class BursaContext : DbContext
    {
        public DbSet<Slider> Sliders { get; set; }

        public DbSet<TouristPlace> TouristPlaces { get; set; }

        public DbSet<District> Districts { get; set; }

        public DbSet<Population> Populations { get; set; }

        public DbSet<Introduction> Introductions { get; set; }

        public DbSet<User> Users { get; set; }

        public BursaContext()
            : base("BursaContext")
        {
        }
    }
}
