using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CandidateSelection.Models.Entities
{
    public class CandidateData
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public string? MiddleName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string? PhoneNumber { get; set; }

        public ICollection<SocialNetwork> SocialNetworks { get; set; } = new List<SocialNetwork>();

        [Required]
        public string Country { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }
    }
}
