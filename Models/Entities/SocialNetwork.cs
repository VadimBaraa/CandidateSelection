using System;
using System.ComponentModel.DataAnnotations;

namespace CandidateSelection.Models.Entities
{
    public class SocialNetwork
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Type { get; set; } = string.Empty;

        public DateTime DateAdded { get; set; }

        public Guid CandidateDataId { get; set; }
        public CandidateData CandidateData { get; set; } = null!;
    }
}
