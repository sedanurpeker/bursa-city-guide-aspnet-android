using System.Data.Entity.Migrations;
using Sehir_Tanitim.Models.Siniflar;

namespace Sehir_Tanitim.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<BursaContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(BursaContext context)
        {
            BaslangicVerisi.Ekle(context);
        }
    }
}
