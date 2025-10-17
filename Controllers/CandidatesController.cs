using CandidateSelection.Data;
using CandidateSelection.Models.DTOs;
using CandidateSelection.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;
using System.Linq;
using System.Threading.Tasks;

namespace CandidateSelection.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class CandidatesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CandidatesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCandidate([FromBody] CreateCandidateRequest request)
        {
            var candidateData = new CandidateData
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                MiddleName = request.MiddleName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Country = request.Country,
                DateOfBirth = request.DateOfBirth,
                SocialNetworks = request.SocialNetworks?.Select(sn => new SocialNetwork
                {
                    Username = sn.Username,
                    Type = sn.Type,
                    DateAdded = DateTime.UtcNow
                }).ToList()
            };

            var candidate = new Candidate
            {
                CandidateData = candidateData,
                LastUpdatedAt = DateTime.UtcNow,
                Schedule = request.Schedule,
                UserId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value) // Get user id from token
            };

            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();

            return Ok(candidate);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCandidate(Guid id, [FromBody] UpdateCandidateRequest request)
        {
            var candidate = await _context.Candidates
                .Include(c => c.CandidateData)
                .ThenInclude(cd => cd.SocialNetworks)
                .SingleOrDefaultAsync(c => c.Id == id);

            if (candidate == null)
            {
                return NotFound();
            }

            // Update CandidateData
            candidate.CandidateData.FirstName = request.FirstName;
            candidate.CandidateData.LastName = request.LastName;
            candidate.CandidateData.MiddleName = request.MiddleName;
            candidate.CandidateData.Email = request.Email;
            candidate.CandidateData.PhoneNumber = request.PhoneNumber;
            candidate.CandidateData.Country = request.Country;
            candidate.CandidateData.DateOfBirth = request.DateOfBirth;

            // Update SocialNetworks
            candidate.CandidateData.SocialNetworks.Clear();
            if (request.SocialNetworks != null)
            {
                foreach (var sn in request.SocialNetworks)
                {
                    candidate.CandidateData.SocialNetworks.Add(new SocialNetwork
                    {
                        Username = sn.Username,
                        Type = sn.Type,
                        DateAdded = DateTime.UtcNow
                    });
                }
            }

            // Update Candidate
            candidate.Schedule = request.Schedule;
            candidate.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(candidate);
        }

        [HttpGet]
        public async Task<IActionResult> GetCandidates([FromQuery] GetCandidatesRequest request)
        {
            var query = _context.Candidates.Include(c => c.CandidateData).ThenInclude(cd => cd.SocialNetworks).AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(request.Search))
            {
                var search = request.Search.ToLower();
                query = query.Where(c =>
                    c.CandidateData.FirstName.ToLower().Contains(search) ||
                    c.CandidateData.LastName.ToLower().Contains(search) ||
                    c.CandidateData.MiddleName.ToLower().Contains(search) ||
                    c.CandidateData.Email.ToLower().Contains(search) ||
                    c.CandidateData.SocialNetworks.Any(sn => sn.Username.ToLower().Contains(search)));
            }

            // Filter by schedule
            if (request.Schedule != null && request.Schedule.Any())
            {
                query = query.Where(c => request.Schedule.Contains(c.Schedule));
            }

            // Filter by "Only Mine"
            if (request.OnlyMine)
            {
                var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                query = query.Where(c => c.UserId == userId);
            }

            // Sorting
            if (!string.IsNullOrEmpty(request.SortBy))
            {
                query = request.SortBy.ToLower() switch
                {
                    "date" => query.OrderBy(c => c.LastUpdatedAt),
                    "date_desc" => query.OrderByDescending(c => c.LastUpdatedAt),
                    _ => query.OrderBy(c => c.CandidateData.LastName)
                };
            }
            else
            {
                query = query.OrderBy(c => c.CandidateData.LastName);
            }

            // Pagination
            var candidates = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return Ok(candidates);
        }
    }
}
