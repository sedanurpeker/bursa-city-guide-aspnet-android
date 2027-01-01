namespace Sehir_Tanitim.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddIntroductionTable : DbMigration
    {
        public override void Up()
        {
            CreateTable("dbo.Introductions", c => new
            {
                Id = c.Int(nullable: false, identity: true),
                Description = c.String(nullable: false)
            }).PrimaryKey(t => t.Id);
        }

        public override void Down()
        {
            DropTable("dbo.Introductions");
        }
    }
}
