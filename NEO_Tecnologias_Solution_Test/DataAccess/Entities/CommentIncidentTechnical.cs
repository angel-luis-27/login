using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace DataAcces.Entities
{
    [Table("TblCommentIncidentTechnical")]
    public class CommentIncidentTechnical
    {
        [Key]
        [Column("Id", Order = 1)]
        public Guid Id { get; set; }

        [Required]
        [StringLength(4000)]
        [Column("Comment", Order = 2)]
        public string Comment { get; set; }

        [ForeignKey("IncidentTechnical")]
        [Column("IdIncidentTechnical", Order = 3)]
        public Guid IdIncidentTechnical { get; set; }

        public virtual IncidentTechnical IncidentTechnical { get; set; } = null;
    }
}