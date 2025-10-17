using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CandidateSelection.Models.Entities
{
    public class Employee
    {
        [Key]
        public Guid Id { get; set; }

        public Guid CandidateDataId { get; set; }
        [ForeignKey("CandidateDataId")]
        public CandidateData CandidateData { get; set; } = null!;

        public DateTime HireDate { get; set; }
    }
}
