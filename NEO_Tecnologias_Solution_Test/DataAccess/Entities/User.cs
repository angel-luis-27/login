using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAcces.Entities
{
    [Table("TblUser")]
    public class User : Person
    {
        public User()
        {
        }

        public User(Guid id, string names, string lastNames, short age) 
            : base(id, names, lastNames, age)
                => IncidentsTechnicals = new List<IncidentTechnical>();

        public virtual ICollection<IncidentTechnical> IncidentsTechnicals { get; set; }
    }
}