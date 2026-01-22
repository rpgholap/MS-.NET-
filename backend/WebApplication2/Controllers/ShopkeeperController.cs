using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.DTO;
using WebApplication2.Enums;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopkeeperController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShopkeeperController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get own shop
        [HttpGet("{shopkeeperId}/shop")]
        public async Task<IActionResult> GetMyShop(int shopkeeperId)
        {
            var shop = await _context.RationShops
                .Include(s => s.Shopkeeper)
                .FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

            if (shop == null)
                return NotFound(new { message = "No shop assigned yet. Contact admin." });

            return Ok(new
            {
                shop.ShopId,
                shop.ShopName,
                shop.Location,
                ShopkeeperName = shop.Shopkeeper.Name,
                Status = shop.Status.ToString(),
                shop.CreatedAt
            });
        }

        
        [HttpGet("pending-citizens")]
        public async Task<IActionResult> GetPendingCitizens()
        {
            var pendingCitizens = await _context.Users
                .Where(u => u.Role == UserRole.CITIZEN && u.Status == UserStatus.Active)
                .Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Email,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(pendingCitizens);
        }

        // Add citizen 
        [HttpPost("{shopkeeperId}/add-citizen")]
        public async Task<IActionResult> AddCitizen(int shopkeeperId, AddCitizendto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Get shopkeeper's shop
            var shop = await _context.RationShops
                .FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

            if (shop == null)
                return NotFound(new { message = "You don't have a shop. Contact admin." });

            // Find citizen by email (must be inactive)
            var citizen = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.CitizenEmail
                    && u.Role == UserRole.CITIZEN
                    && u.Status == UserStatus.Active);

            if (citizen == null)
                return NotFound(new { message = "Citizen not found or already verified" });

            // Check if email already has a ration card
            var existingCard = await _context.RationCards
                .FirstOrDefaultAsync(r => r.CitizenEmail == dto.CitizenEmail);

            if (existingCard != null)
                return BadRequest(new { message = "This citizen already has a ration card" });

            // Check duplicate card number
            var cardExists = await _context.RationCards
                .AnyAsync(r => r.CardNumber == dto.CardNumber);

            if (cardExists)
                return BadRequest(new { message = "This card number already exists" });

            // Create ration card
            var rationCard = new RationCard
            {
                CitizenEmail = dto.CitizenEmail,
                CardNumber = dto.CardNumber,
                HeadOfFamilyName = dto.HeadOfFamilyName,
                FamilyMemberCount = dto.FamilyMemberCount,
                Address = dto.Address,
                ShopId = shop.ShopId,
                Status = RationCardStatus.Verified,
                IssueDate = DateTime.Now
            };

            // Activate citizen
            citizen.Status = UserStatus.Active;

            _context.RationCards.Add(rationCard);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Citizen verified and added successfully",
                rationCard = new
                {
                    rationCard.CardNumber,
                    rationCard.HeadOfFamilyName,
                    rationCard.FamilyMemberCount,
                    rationCard.Address,
                    CitizenEmail = rationCard.CitizenEmail,
                    CitizenName = citizen.Name,
                    ShopName = shop.ShopName,
                    ShopLocation = shop.Location,
                    rationCard.IssueDate
                }
            });
        }

        // Get all citizens under shop
        [HttpGet("{shopkeeperId}/citizens")]
        public async Task<IActionResult> GetCitizensUnderMyShop(int shopkeeperId)
        {
            var shop = await _context.RationShops
                .FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

            if (shop == null)
                return NotFound(new { message = "Shop not found" });

            var citizens = await _context.RationCards
                .Where(rc => rc.ShopId == shop.ShopId)
                .Include(rc => rc.Citizen)
                .Select(rc => new
                {
                    rc.CardNumber,
                    rc.HeadOfFamilyName,
                    rc.FamilyMemberCount,
                    rc.Address,
                    CitizenName = rc.Citizen.Name,
                    CitizenEmail = rc.CitizenEmail,
                    Status = rc.Status.ToString(),
                    rc.IssueDate
                })
                .ToListAsync();

            return Ok(citizens);
        }

        // Get stock allocations
        [HttpGet("stock-allocation/{shopkeeperId}")]
        public async Task<IActionResult> GetMyAllocations(int shopkeeperId)
        {
            var shop = await _context.RationShops
                .FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

            if (shop == null)
                return BadRequest(new { message = "Shop not found" });

            var allocations = await _context.StockAllocations
                .Where(a => a.ShopId == shop.ShopId)
                .OrderByDescending(a => a.AllocatedDate)
                .Select(a => new
                {
                    a.AllocationId,
                    a.MonthYear,
                    Grain = a.grain.ToString(),
                    a.QuantityAllocated,
                    Status = a.Status.ToString(),
                    a.AllocatedDate
                })
                .ToListAsync();

            return Ok(allocations);
        }

        // Confirm stock received
        [HttpPut("confirm-stock/{ShopId}")]
        public async Task<IActionResult> ConfirmStockReceived(int ShopId)
        {
            var allocation = await _context.StockAllocations.FindAsync(ShopId);

            if (allocation == null)
                return NotFound(new { message = "Allocation not found" });

            allocation.Status = AllocationStatus.Completed;

            
            var existingStock = await _context.RationShopStock
                .FirstOrDefaultAsync(s => s.ShopId == allocation.ShopId && s.grain == allocation.grain);

            if (existingStock != null)
            {
                existingStock.AvailableStock += allocation.QuantityAllocated;
                existingStock.LastUpdated = DateTime.Now;
            }
            else
            {
                var newStock = new RationShopStock
                {
                    ShopId = allocation.ShopId,
                    grain = allocation.grain,
                    AvailableStock = allocation.QuantityAllocated,
                    LastUpdated = DateTime.Now
                };
                _context.RationShopStock.Add(newStock);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Stock received and updated successfully",

            });
        }

        // View current stock
        [HttpGet("my-stock/{shopId}")]
        public async Task<IActionResult> ViewCurrentStock(int shopId)
        {
            var stock = await _context.RationShopStock
                .Where(s => s.ShopId == shopId)
                .Select(s => new
                {
                    Grain = s.grain.ToString(),
                    AvailableQuantity = s.AvailableStock,
                    LastUpdated = s.LastUpdated
                })
                .ToListAsync();

            if (!stock.Any())
                return NotFound(new { message = "No stock available" });

            return Ok(stock);
        }

        // Distribute ration
        [HttpPost("distribute-ration")]
        public async Task<IActionResult> DistributeRation(DistributeRationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            var rationCard = await _context.RationCards
                .Include(r => r.Shop)
                .Include(r => r.Citizen)
                .FirstOrDefaultAsync(r => r.CardNumber == dto.CardNumber);

            if (rationCard == null)
                return NotFound(new { message = "Ration card not found" });

            if (rationCard.Status != RationCardStatus.Verified)
                return BadRequest(new { message = "Ration card not verified" });

            
            var entitlement = await _context.MonthlyEntitlements
                .FirstOrDefaultAsync(e => e.grain == dto.Grain);

            if (entitlement == null)
                return NotFound(new { message = "Monthly entitlement not set for this grain" });

            decimal requiredQuantity = entitlement.QuantityPerPerson * rationCard.FamilyMemberCount;

            
            var shopStock = await _context.RationShopStock
                .FirstOrDefaultAsync(s => s.ShopId == rationCard.ShopId && s.grain == dto.Grain);

            if (shopStock == null || shopStock.AvailableStock < requiredQuantity)
                return BadRequest(new
                {
                    message = "Insufficient stock",
                });

            
            var distributionLog = new RationDistributionLogs
            {
                CardNumber = dto.CardNumber,
                ShopId = rationCard.ShopId,
                grain = dto.Grain,
                QuantityGiven = requiredQuantity,
                DistributionMonth = DateTime.Now.ToString("yyyy-MM"),
                DistributionDate = DateTime.Now,
                Status = DistributionStatus.Success
            };

            
            shopStock.AvailableStock -= requiredQuantity;
            shopStock.LastUpdated = DateTime.Now;

            _context.RationDistributionLogs.Add(distributionLog);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Ration distributed successfully",
                quantityGiven = requiredQuantity,
                grain = dto.Grain.ToString(),
                familyMembers = rationCard.FamilyMemberCount,
                perPersonQuantity = entitlement.QuantityPerPerson,
                nextDistributionDate = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd"),
                citizenName = rationCard.Citizen.Name,
                headOfFamily = rationCard.HeadOfFamilyName
            });
        }


        [HttpGet("distribution-history/{shopkeeperId}")]
        public async Task<IActionResult> GetDistributionHistory(int shopkeeperId)
        {
            var shop = await _context.RationShops
                .FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

            if (shop == null)
                return NotFound(new { message = "Shop not found" });

            var history = await _context.RationDistributionLogs
                .Where(d => d.ShopId == shop.ShopId)
                .Include(d => d.RationCard)
                .Select(d => new
                {
                    d.DistributionId,
                    d.CardNumber,
                    HeadOfFamily = d.RationCard.HeadOfFamilyName,
                    Grain = d.grain.ToString(),
                    d.QuantityGiven,
                    d.DistributionMonth,
                    d.DistributionDate,
                    Status = d.Status.ToString()
                })
                .OrderByDescending(d => d.DistributionDate)
                .ToListAsync();

            return Ok(history);
        }
    }
}