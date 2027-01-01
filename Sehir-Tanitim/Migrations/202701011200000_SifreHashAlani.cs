namespace Sehir_Tanitim.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class SifreHashAlani : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Users", "Sifre", c => c.String(nullable: false, maxLength: 100));
        }

        public override void Down()
        {
            AlterColumn("dbo.Users", "Sifre", c => c.String(nullable: false, maxLength: 20));
        }
    }
}
