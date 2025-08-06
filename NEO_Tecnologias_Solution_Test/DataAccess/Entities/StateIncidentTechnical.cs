using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace DataAcces.Entities
{
    [Table("TblStateIncidentTechnical")]
    public class StateIncidentTechnical
    {
        public StateIncidentTechnical()
            => IncidentsTechnicals = new List<IncidentTechnical>();

        [Key]
        [Column("Id", Order = 1)]
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column("Name", Order = 2)]
        public string Name { get; set; }

        public virtual ICollection<IncidentTechnical> IncidentsTechnicals { get; set; }
    }
}