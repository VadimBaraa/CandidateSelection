using System.ComponentModel.DataAnnotations;

namespace CandidateSelection.Models.DTOs
{
    public class SearchRequest
    {
        [Required]
        public string FullName { get; set; }
    }
}
