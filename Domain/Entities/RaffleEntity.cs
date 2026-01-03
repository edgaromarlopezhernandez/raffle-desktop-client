using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace Domain.Entities
{
    [Table("raffles")]
    public class RaffleEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column("name")]
        public string Name { get; set; }
        [Column("description")]
        public string Description { get; set; }
        [Column("start_date")]
        public DateTime StartDate { get; set; }
        [Column("end_date")]
        public DateTime EndDate { get; set; }
        [Column("prize")]
        public double Prize { get; set; }
        [Column("status")]
        public string Status { get; set; }
        [InverseProperty("Raffle")]
        public ICollection<TicketEntity>? Tickets { get; set; }
    }
}