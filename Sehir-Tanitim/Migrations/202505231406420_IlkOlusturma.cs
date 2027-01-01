namespace Sehir_Tanitim.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class IlkOlusturma : DbMigration
    {
        public override void Up()
        {
            CreateTable("dbo.Districts", c => new
            {
                Id = c.Int(nullable: false, identity: true),
                Ad = c.String(nullable: false),
                Nufus = c.Int(nullable: false),
                YuzOlcumu = c.Int(nullable: false)
            }).PrimaryKey(t => t.Id);
            CreateTable("dbo.Populations", c => new
            {
                Id = c.Int(nullable: false, identity: true),
                Yil = c.Int(nullable: false),
                NufusSayisi = c.Int(nullable: false),
                KadinSayisi = c.Int(nullable: false),
                ErkekSayisi = c.Int(nullable: false)
            }).PrimaryKey(t => t.Id);
            CreateTable("dbo.Sliders", c => new
            {
                Id = c.Int(nullable: false, identity: true),
                FotoUrl = c.String(nullable: false)
            }).PrimaryKey(t => t.Id);
            CreateTable("dbo.TouristPlaces", c => new
            {
                Id = c.Int(nullable: false, identity: true),
                Ad = c.String(nullable: false)
            }).PrimaryKey(t => t.Id);
        }

        public override void Down()
        {
            DropTable("dbo.TouristPlaces");
            DropTable("dbo.Sliders");
            DropTable("dbo.Populations");
            DropTable("dbo.Districts");
        }
    }
}
