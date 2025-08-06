namespace DataAccess.Persistence.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NEOTecnologias : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.TblCommentIncidentTechnical",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Comment = c.String(nullable: false, maxLength: 4000),
                        IdIncidentTechnical = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.TblIncidentTechnical", t => t.IdIncidentTechnical, cascadeDelete: true)
                .Index(t => t.IdIncidentTechnical);
            
            CreateTable(
                "dbo.TblIncidentTechnical",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Title = c.String(nullable: false, maxLength: 100),
                        Description = c.String(nullable: false, maxLength: 4000),
                        IdStateIncidentTechnical = c.Guid(nullable: false),
                        IdPriority = c.Guid(nullable: false),
                        CreateAt = c.DateTime(nullable: false),
                        UpdateAt = c.DateTime(),
                        IdUser = c.Guid(nullable: false),
                        IdTechnical = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.TblPriority", t => t.IdPriority, cascadeDelete: true)
                .ForeignKey("dbo.TblStateIncidentTechnical", t => t.IdStateIncidentTechnical, cascadeDelete: true)
                .ForeignKey("dbo.TblTechnical", t => t.IdTechnical, cascadeDelete: true)
                .ForeignKey("dbo.TblUser", t => t.IdUser, cascadeDelete: true)
                .Index(t => t.IdPriority)
                .Index(t => t.IdStateIncidentTechnical)
                .Index(t => t.IdTechnical)
                .Index(t => t.IdUser);
            
            CreateTable(
                "dbo.TblPriority",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TblStateIncidentTechnical",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Name = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TblTechnical",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Names = c.String(nullable: false, maxLength: 50),
                        LastNames = c.String(nullable: false, maxLength: 75),
                        Age = c.Short(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TblUser",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Names = c.String(nullable: false, maxLength: 50),
                        LastNames = c.String(nullable: false, maxLength: 75),
                        Age = c.Short(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TblCommentIncidentTechnical", "IdIncidentTechnical", "dbo.TblIncidentTechnical");
            DropForeignKey("dbo.TblIncidentTechnical", "IdUser", "dbo.TblUser");
            DropForeignKey("dbo.TblIncidentTechnical", "IdTechnical", "dbo.TblTechnical");
            DropForeignKey("dbo.TblIncidentTechnical", "IdStateIncidentTechnical", "dbo.TblStateIncidentTechnical");
            DropForeignKey("dbo.TblIncidentTechnical", "IdPriority", "dbo.TblPriority");
            DropIndex("dbo.TblCommentIncidentTechnical", new[] { "IdIncidentTechnical" });
            DropIndex("dbo.TblIncidentTechnical", new[] { "IdUser" });
            DropIndex("dbo.TblIncidentTechnical", new[] { "IdTechnical" });
            DropIndex("dbo.TblIncidentTechnical", new[] { "IdStateIncidentTechnical" });
            DropIndex("dbo.TblIncidentTechnical", new[] { "IdPriority" });
            DropTable("dbo.TblUser");
            DropTable("dbo.TblTechnical");
            DropTable("dbo.TblStateIncidentTechnical");
            DropTable("dbo.TblPriority");
            DropTable("dbo.TblIncidentTechnical");
            DropTable("dbo.TblCommentIncidentTechnical");
        }
    }
}
