using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Raffle.DTOs
{
    public class TicketDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        [JsonPropertyName("ticketNumber")]
        public string TicketNumber { get; set; }
        [JsonPropertyName("status")]
        public string Status { get; set; }
        [JsonPropertyName("sectionDate")]
        public string? SectionDate { get; set; }
        [JsonPropertyName("soldDate")]
        public string? SoldDate { get; set; }
        [JsonPropertyName("raffleId")]
        public string RaffleId { get; set; }
        [JsonPropertyName("participant")]
        public ParticipantDto? Participant { get; set; }
    }

}
