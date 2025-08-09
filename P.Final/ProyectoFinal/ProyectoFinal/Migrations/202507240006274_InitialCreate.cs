namespace ProyectoFinal.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Citas",
                c => new
                    {
                        CitaID = c.Int(nullable: false, identity: true),
                        PacienteID = c.Int(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        Hora = c.Time(nullable: false, precision: 7),
                        ServicioID = c.Int(nullable: false),
                        TerapeutaID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.CitaID)
                .ForeignKey("dbo.Pacientes", t => t.PacienteID, cascadeDelete: true)
                .ForeignKey("dbo.Servicios", t => t.ServicioID, cascadeDelete: true)
                .ForeignKey("dbo.Terapeutas", t => t.TerapeutaID, cascadeDelete: true)
                .Index(t => t.PacienteID)
                .Index(t => t.ServicioID)
                .Index(t => t.TerapeutaID);
            
            CreateTable(
                "dbo.Pacientes",
                c => new
                    {
                        PacienteID = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        Telefono = c.String(),
                    })
                .PrimaryKey(t => t.PacienteID);
            
            CreateTable(
                "dbo.Servicios",
                c => new
                    {
                        ServicioID = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                        Precio = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DuracionMinutos = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ServicioID);
            
            CreateTable(
                "dbo.Terapeutas",
                c => new
                    {
                        TerapeutaID = c.Int(nullable: false, identity: true),
                        Nombre = c.String(),
                    })
                .PrimaryKey(t => t.TerapeutaID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Citas", "TerapeutaID", "dbo.Terapeutas");
            DropForeignKey("dbo.Citas", "ServicioID", "dbo.Servicios");
            DropForeignKey("dbo.Citas", "PacienteID", "dbo.Pacientes");
            DropIndex("dbo.Citas", new[] { "TerapeutaID" });
            DropIndex("dbo.Citas", new[] { "ServicioID" });
            DropIndex("dbo.Citas", new[] { "PacienteID" });
            DropTable("dbo.Terapeutas");
            DropTable("dbo.Servicios");
            DropTable("dbo.Pacientes");
            DropTable("dbo.Citas");
        }
    }
}
