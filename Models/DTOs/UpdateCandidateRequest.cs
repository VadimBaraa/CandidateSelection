using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CandidateSelection.Models.Entities;

namespace CandidateSelection.Models.DTOs
{
    public class UpdateCandidateRequest
    {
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

        public List<SocialNetworkDto> SocialNetworks { get; set; } = new();

        [Required]
        public string Country { get; set; } = string.Empty;

        public System.DateTime DateOfBirth { get; set; }

        [Required]
        public WorkSchedule Schedule { get; set; }
    }
}
