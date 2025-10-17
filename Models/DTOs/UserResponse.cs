using System;

namespace CandidateSelection.Models.DTOs
{
    public class UserResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Login { get; set; }
    }
}