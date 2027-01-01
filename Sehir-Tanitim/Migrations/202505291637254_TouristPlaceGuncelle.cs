namespace Sehir_Tanitim.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class TouristPlaceGuncelle : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TouristPlaces", "Aciklama", c => c.String(nullable: false));
            AddColumn("dbo.TouristPlaces", "GorselUrl", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.TouristPlaces", "GorselUrl");
            DropColumn("dbo.TouristPlaces", "Aciklama");
        }
    }
}
