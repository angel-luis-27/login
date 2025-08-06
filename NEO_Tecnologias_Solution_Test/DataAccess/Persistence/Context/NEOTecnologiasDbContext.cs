using DataAcces.Entities;
using DataAcces.Persistence.Contracts;
using System.Data.Entity;

namespace DataAcces.Persistence.Context
{
    public class NEOTecnologiasDbContext : NEOTecnologiasDbContextBase
    {
        public NEOTecnologiasDbContext()
            : base("DefaultConnection")
        {
        }

        public DbSet<CommentIncidentTechnical> CommentsIncidentsTechnicals { get; set; }
        public DbSet<IncidentTechnical> IncidentsTechnicals { get; set; }
        public DbSet<Priority> Priorities { get; set; }
        public DbSet<StateIncidentTechnical> StatesIncidentsTechnicals { get; set; }
        public DbSet<Technical> Technicals { get; set; }
        public DbSet<User> Users { get; set; }
    }
}