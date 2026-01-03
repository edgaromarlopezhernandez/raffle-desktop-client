using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
namespace Domain.Entities
{
    [Table("tickets")]
    public class TicketEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column("ticket_number")]
        public long TicketNumber { get; set; }
        [Column("status")]
        public string Status { get; set; }
        [Column("section_date")]
        public DateTime? SectionDate { get; set; }
        [Column("sold_date")]
        public DateTime? SoldDate { get; set; }
        [ForeignKey("RaffleId")]
        public long RaffleId { get; set; }
        [InverseProperty("Tickets")]
        public RaffleEntity Raffle { get; set; }
        [InverseProperty("Ticket")]
        public ParticipantEntity? Participant { get; set; }
    }
}