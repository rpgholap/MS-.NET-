using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Enums;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitizenController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CitizenController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get own ration card details
        [HttpGet("my-ration-card/{email}")]
        public async Task<IActionResult> GetMyRationCard(string email)
        {
            var rationCard = await _context.RationCards
                .Include(r => r.Shop)
                .FirstOrDefaultAsync(r => r.CitizenEmail == email);

            if (rationCard == null)
                return NotFound(new { message = "Ration card not found for this user" });

            return Ok(new
            {
                rationCard.CardNumber,
                rationCard.HeadOfFamilyName,
                rationCard.FamilyMemberCount,
                rationCard.Address,
                ShopName = rationCard.Shop.ShopName,
                ShopLocation = rationCard.Shop.Location,
                Status = rationCard.Status.ToString(),
                rationCard.IssueDate
            });
        }

        // Get all entitlements
        [HttpGet("my-entitlements")]
        public async Task<IActionResult> GetEntitlements()
        {
            var entitlements = await _context.MonthlyEntitlements
                .Select(e => new
                {
                    e.EntitlementId,
                    GrainType = e.grain.ToString(),
                    e.QuantityPerPerson
                })
                .ToListAsync();

            return Ok(entitlements);
        }

        // Get own distribution history
        [HttpGet("my-distributions/{cardNumber}")]
        public async Task<IActionResult> GetMyDistributions(string cardNumber)
        {
            var history = await _context.RationDistributionLogs
                .Where(d => d.CardNumber == cardNumber)
                .Include(d => d.Shop)
                .OrderByDescending(d => d.DistributionDate)
                .Select(d => new
                {
                    d.DistributionId,
                    Grain = d.grain.ToString(),
                    d.QuantityGiven,
                    d.DistributionMonth,
                    d.DistributionDate,
                    ShopName = d.Shop.ShopName,
                    Status = d.Status.ToString()
                })
                .ToListAsync();

            return Ok(history);
        }
    }
}
