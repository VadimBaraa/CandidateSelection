using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CandidateSelection.Models.Entities
{
    public enum ResultType
    {
        Candidate,
        Employee
    }

    public class CheckEvent
    {
        [Key]
        public Guid Id { get; set; }

        public Guid CheckId { get; set; }
        [ForeignKey("CheckId")]
        public Check Check { get; set; } = null!;

        [Required]
        public ResultType Type { get; set; }

        public Guid? FoundEntityId { get; set; } // Can be CandidateId or EmployeeId
    }
}
