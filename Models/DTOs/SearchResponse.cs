using CandidateSelection.Models.Entities;
using System.Collections.Generic;

namespace CandidateSelection.Models.DTOs
{
    public class SearchResponse
    {
        public List<Candidate> FoundCandidates { get; set; }
        public List<Employee> FoundEmployees { get; set; }
    }
}
