using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CandidateSelection.Models.Entities
{
    public class Check
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        [ForeignKey("UserId")]
        public User Checker { get; set; } = null!;

        public DateTime Date { get; set; }

        [Required]
        public string SearchedData { get; set; } = string.Empty;

        public ICollection<CheckEvent> Events { get; set; } = new List<CheckEvent>();
    }
}
