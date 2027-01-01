namespace Sehir_Tanitim.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class DistrictEkleme : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Districts", "Ad", c => c.String(nullable: false, maxLength: 100));
        }

        public override void Down()
        {
            AlterColumn("dbo.Districts", "Ad", c => c.String(nullable: false));
        }
    }
}
