using CandidateSelection.Data;
using CandidateSelection.Models.DTOs;
using CandidateSelection.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CandidateSelection.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly TelegramService _telegramService;

        public SearchController(ApplicationDbContext context, TelegramService telegramService)
        {
            _context = context;
            _telegramService = telegramService;
        }

        [HttpPost]
        public async Task<IActionResult> Search([FromBody] SearchRequest request)
        {
            var searchName = request.FullName.ToLower();

            var foundCandidates = await _context.Candidates
                .Include(c => c.CandidateData)
                .Where(c => (c.CandidateData.FirstName + " " + c.CandidateData.LastName).ToLower().Contains(searchName) ||
                            (c.CandidateData.FirstName + " " + c.CandidateData.MiddleName + " " + c.CandidateData.LastName).ToLower().Contains(searchName))
                .ToListAsync();

            var foundEmployees = await _context.Employees
                .Include(e => e.CandidateData)
                .Where(e => (e.CandidateData.FirstName + " " + e.CandidateData.LastName).ToLower().Contains(searchName) ||
                            (e.CandidateData.FirstName + " " + e.CandidateData.MiddleName + " " + e.CandidateData.LastName).ToLower().Contains(searchName))
                .ToListAsync();

            var response = new SearchResponse
            {
                FoundCandidates = foundCandidates,
                FoundEmployees = foundEmployees
            };

            // Send notification to Telegram
            var message = new StringBuilder();
            message.AppendLine($"Search performed by: {User.Identity.Name}");
            message.AppendLine($"Search term: {request.FullName}");
            message.AppendLine($"Date: {DateTime.UtcNow}");
            message.AppendLine();
            message.AppendLine("Found Candidates:");
            if (foundCandidates.Any())
            {
                foreach (var candidate in foundCandidates)
                {
                    message.AppendLine($"- {candidate.CandidateData.FirstName} {candidate.CandidateData.LastName} ({candidate.CandidateData.Email})");
                }
            }
            else
            {
                message.AppendLine("None");
            }

            message.AppendLine();
            message.AppendLine("Found Employees:");
            if (foundEmployees.Any())
            {
                foreach (var employee in foundEmployees)
                {
                    message.AppendLine($"- {employee.CandidateData.FirstName} {employee.CandidateData.LastName} ({employee.CandidateData.Email})");
                }
            }
            else
            {
                message.AppendLine("None");
            }

            await _telegramService.SendMessageAsync(message.ToString());

            return Ok(response);
        }
    }
}
