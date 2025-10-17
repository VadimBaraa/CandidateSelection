using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CandidateSelection.Models.Entities
{
    public enum WorkSchedule
    {
        Office,
        Hybrid,
        Remote
    }

    public class Candidate
    {
        [Key]
        public Guid Id { get; set; }

        public Guid CandidateDataId { get; set; }
        [ForeignKey("CandidateDataId")]
        public CandidateData CandidateData { get; set; } = null!;

        public DateTime LastUpdatedAt { get; set; }

        [Required]
        public WorkSchedule Schedule { get; set; }
        
        public Guid? UserId { get; set; }
        [ForeignKey("UserId")]
        public User? AddedBy { get; set; }
    }
}
