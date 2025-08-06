namespace DataAccess.Persistence.Migrations
{
    using DataAcces.Entities;
    using DataAcces.Persistence.Context;
    using System;
    using System.Data.Entity.Migrations;

    internal sealed class Configuration : DbMigrationsConfiguration<NEOTecnologiasDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(NEOTecnologiasDbContext context)
        {
            context.Users.AddOrUpdate(u => u.Id,
                new User(Guid.Parse("e2d293c0-8428-4045-9e6d-c1b26310f828"), "Usuario", "de Sistema 1", 21),
                new User(Guid.Parse("53f06d81-e965-49ae-ace1-0120535bbdae"), "Usuario", "de Sistema 2", 22),
                new User(Guid.Parse("021b40f9-86dd-48b1-bb82-e2db2b037842"), "Usuario", "de Sistema 3", 23));

            context.Technicals.AddOrUpdate(t => t.Id,
                new Technical(Guid.Parse("385b8e8b-301b-4934-ac7c-854d464e94fd"), "Técnico", "del Sistema 1", 21),
                new Technical(Guid.Parse("44728463-0118-462b-8631-f707686bda37"), "Técnico", "del Sistema 2", 22),
                new Technical(Guid.Parse("ede8f9b7-8730-4a54-9c74-d3bf8c12f7a2"), "Técnico", "del Sistema 3", 23));

            context.Priorities.AddOrUpdate(p => p.Id,
                new Priority
                {
                    Id = Guid.Parse("079a7219-e2f1-49c5-bd68-fdb72703405e"),
                    Name = "Alta"
                },
                new Priority
                {
                    Id = Guid.Parse("d6c44823-3106-49f4-8720-898cf9f363af"),
                    Name = "Baja"
                },
                new Priority
                {
                    Id = Guid.Parse("856fdd64-0eb7-42f6-9e51-84c1f4fffa5d"),
                    Name = "Crítica"
                },
                new Priority
                {
                    Id = Guid.Parse("1ec1e997-fe1e-42b8-bf64-4abb1ad88970"),
                    Name = "Media"
                });

            context.StatesIncidentsTechnicals.AddOrUpdate(s => s.Id,
                new StateIncidentTechnical
                {
                    Id = Guid.Parse("ddecdddd-bd28-41ef-b8ec-8380b062572f"),
                    Name = "Abierta"
                },
                new StateIncidentTechnical
                {
                    Id = Guid.Parse("7fd4f91b-e799-4caf-960a-0858854ddebc"),
                    Name = "Cerrada"
                },
                new StateIncidentTechnical
                {
                    Id = Guid.Parse("f0304966-61e7-4aaf-9a1b-95ddd6a2b8e5"),
                    Name = "En Progreso"
                },
                new StateIncidentTechnical
                {
                    Id = Guid.Parse("ef32dc37-76c6-42b2-8117-1a3dc91cfd1a"),
                    Name = "Resuelta"
                });

            context.SaveChanges();
        }
    }
}
