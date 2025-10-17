using CandidateSelection.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CandidateSelection.Models.DTOs
{
    public class GetCandidatesRequest
    {
        [FromQuery(Name = "page")]
        public int Page { get; set; } = 1;

        [FromQuery(Name = "pageSize")]
        public int PageSize { get; set; } = 10;

        [FromQuery(Name = "search")]
        public string? Search { get; set; }

        [FromQuery(Name = "sortBy")]
        public string? SortBy { get; set; }

        [FromQuery(Name = "schedule")]
        public List<WorkSchedule>? Schedule { get; set; }

        [FromQuery(Name = "onlyMine")]
        public bool OnlyMine { get; set; } = false;
    }
}
