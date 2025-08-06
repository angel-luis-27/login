using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAcces.Entities
{
    public abstract class Person
    {
        public Person()
        {
        }

        protected Person(Guid id, string names, string lastNames, Int16 age) 
            => (Id, Names, LastNames, this.age) = (id, names, lastNames, age);

        [Key]
        [Column("Id", Order = 1)]
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column("Names", Order = 2)]
        public string Names { get; set; }

        [Required]
        [StringLength(75)]
        [Column("LastNames", Order = 3)]
        public string LastNames { get; set; }

        [Required]
        [Column("Age", Order = 4)]
        public Int16 age { get; set; }
    }
}