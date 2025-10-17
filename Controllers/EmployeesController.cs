using CandidateSelection.Data;
using CandidateSelection.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace CandidateSelection.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("promote/{candidateId}")]
        public async Task<IActionResult> PromoteCandidate(Guid candidateId)
        {
            var candidate = await _context.Candidates
                .Include(c => c.CandidateData)
                .SingleOrDefaultAsync(c => c.Id == candidateId);

            if (candidate == null)
            {
                return NotFound("Candidate not found.");
            }

            var employee = new Employee
            {
                CandidateData = candidate.CandidateData,
                HireDate = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            _context.Candidates.Remove(candidate);

            await _context.SaveChangesAsync();

            return Ok(employee);
        }
    }
}
