using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace DataAcces.Entities
{
    [Table("TblIncidentTechnical")]
    public class IncidentTechnical
    {
        public IncidentTechnical()
            => CommentsIncidentsTechnicals = new List<CommentIncidentTechnical>();

        [Key]
        [Column("Id", Order = 1)]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        [Column("Title", Order = 2)]
        public string Title { get; set; }

        [Required]
        [StringLength(4000)]
        [Column("Description", Order = 3)]
        public string Description { get; set; }

        [ForeignKey("StateIncidentTechnical")]
        [Column("IdStateIncidentTechnical", Order = 4)]
        public Guid IdStateIncidentTechnical { get; set; }

        [ForeignKey("Priority")]
        [Column("IdPriority", Order = 5)]
        public Guid IdPriority { get; set; }

        [Column("CreateAt", Order = 6)]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        [Column("UpdateAt", Order = 7)]
        public DateTime? UpdateAt { get; set; } = null;

        [ForeignKey("User")]
        [Column("IdUser", Order = 8)]
        public Guid IdUser { get; set; }

        [ForeignKey("Technical")]
        [Column("IdTechnical", Order = 9)]
        public Guid IdTechnical { get; set; }

        public virtual StateIncidentTechnical StateIncidentTechnical { get; set; } = null;

        public virtual Priority Priority { get; set; } = null;

        public virtual User User { get; set; } = null;

        public virtual Technical Technical { get; set; } = null;

        public virtual ICollection<CommentIncidentTechnical> CommentsIncidentsTechnicals { get; set; }
    }
}