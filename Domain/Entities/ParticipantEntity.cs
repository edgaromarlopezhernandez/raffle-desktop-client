using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Domain.Entities
{
    [Table("participants")]
    public class ParticipantEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        [Column("name")]
        public string Name { get; set; }
        [Column("last_name")]
        public string LastName { get; set; }
        [Column("second_last_name")]
        public string SecondLastName { get; set; }
        [Column("email")]
        public string? Email { get; set; }
        [Column("phone")]
        public string Phone { get; set; }
        [ForeignKey("TicketId")]
        public long TicketId { get; set; }
        [InverseProperty("Participant")]
        public TicketEntity Ticket { get; set; }
    }
}