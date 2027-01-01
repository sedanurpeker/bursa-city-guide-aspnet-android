namespace Sehir_Tanitim.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddRoleToUser : DbMigration
    {
        public override void Up()
        {
            CreateTable("dbo.Users", c => new
            {
                Id = c.Int(nullable: false, identity: true),
                Ad = c.String(nullable: false, maxLength: 50),
                Soyad = c.String(nullable: false, maxLength: 50),
                Email = c.String(nullable: false, maxLength: 100),
                Sifre = c.String(nullable: false, maxLength: 20),
                Rol = c.String(nullable: false)
            }).PrimaryKey(t => t.Id);
        }

        public override void Down()
        {
            DropTable("dbo.Users");
        }
    }
}
