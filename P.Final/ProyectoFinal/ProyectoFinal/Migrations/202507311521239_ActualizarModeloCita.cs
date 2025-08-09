namespace ProyectoFinal.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActualizarModeloCita : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Citas", new[] { "PacienteID" });
            DropIndex("dbo.Citas", new[] { "ServicioID" });
            DropIndex("dbo.Citas", new[] { "TerapeutaID" });
            CreateIndex("dbo.Citas", "PacienteId");
            CreateIndex("dbo.Citas", "ServicioId");
            CreateIndex("dbo.Citas", "TerapeutaId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Citas", new[] { "TerapeutaId" });
            DropIndex("dbo.Citas", new[] { "ServicioId" });
            DropIndex("dbo.Citas", new[] { "PacienteId" });
            CreateIndex("dbo.Citas", "TerapeutaID");
            CreateIndex("dbo.Citas", "ServicioID");
            CreateIndex("dbo.Citas", "PacienteID");
        }
    }
}
