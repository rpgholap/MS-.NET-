using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using WebApplication2.Data;
using WebApplication2.DTO;
using WebApplication2.Enums;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    //[Authorize(Roles = "SHOPKEEPER")]
    [Route("api/[controller]")]
    [ApiController]
    public class ShopkeeperController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailOtp _emailotp;

        public ShopkeeperController(ApplicationDbContext context, IEmailOtp emailotp)
        {
            _context = context;
            _emailotp = emailotp;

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

        //[Authorize(Roles = "SHOPKEEPER")]
        //[HttpGet("pending-citizens")]
        //public async Task<IActionResult> GetPendingCitizens()
        //{
        //    var pendingCitizens = await _context.Users
        //        .Where(u => u.Role == UserRole.CITIZEN && u.Status == UserStatus.Active)
        //        .Select(u => new
        //        {
        //            u.UserId,
        //            u.Name,
        //            u.Email,
        //            u.CreatedAt
        //        })
        //        .ToListAsync();

        //    return Ok(pendingCitizens);
        //}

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

        // Update citizen
        [HttpPut("{shopkeeperId}/update-citizen/{cardNumber}")]
        public async Task<IActionResult> UpdateCitizen(int shopkeeperId, string cardNumber, [FromBody] UpdateCitizendto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var shop = await _context.RationShops
                .FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

            if (shop == null)
                return NotFound(new { message = "Shop not found for this shopkeeper" });

            var rationCard = await _context.RationCards
                .FirstOrDefaultAsync(rc => rc.CardNumber == cardNumber && rc.ShopId == shop.ShopId);

            if (rationCard == null)
                return NotFound(new { message = "Ration card not found under your shop" });

            rationCard.HeadOfFamilyName = dto.HeadOfFamilyName;
            rationCard.FamilyMemberCount = dto.FamilyMemberCount;
            rationCard.Address = dto.Address;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Citizen details updated successfully" });
        }

        // Delete citizen
        [HttpDelete("{shopkeeperId}/delete-citizen/{*citizenEmail}")]
        public async Task<IActionResult> DeleteCitizen(int shopkeeperId, string citizenEmail)
        {
            var shop = await _context.RationShops
                .FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

            if (shop == null)
                return NotFound(new { message = "Shop not found for this shopkeeper" });

            var rationCard = await _context.RationCards
                .FirstOrDefaultAsync(rc => rc.CitizenEmail == citizenEmail && rc.ShopId == shop.ShopId);

            if (rationCard == null)
                return NotFound(new { message = "Ration card not found under your shop" });

            // 1. Delete associated distribution logs to avoid FK restriction
            var logs = await _context.RationDistributionLogs
                .Where(l => l.CardNumber == rationCard.CardNumber)
                .ToListAsync();
            if (logs.Any())
                _context.RationDistributionLogs.RemoveRange(logs);

            // 2. Delete associated OTPs
            var otps = await _context.otps
                .Where(o => o.CardNumber == rationCard.CardNumber || o.CitizenEmail == citizenEmail)
                .ToListAsync();
            if (otps.Any())
                _context.otps.RemoveRange(otps);

            // 3. Delete the Ration Card
            _context.RationCards.Remove(rationCard);
            
            await _context.SaveChangesAsync();

            return Ok(new { message = "Citizen removed from registry successfully" });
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

        //Confirm all pending allocations for shopkeeper's shop
        //[HttpPut("confirm-all-pending-stock/{shopkeeperId}")]
        //public async Task<IActionResult> ConfirmAllPendingStock(int shopkeeperId)
        //{

        //    var shop = await _context.RationShops
        //        .FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

        //    if (shop == null)
        //        return NotFound(new { message = "Shop not found for this shopkeeper" });

        //    // Get all pending allocations for this shop
        //    var pendingAllocations = await _context.StockAllocations
        //        .Where(a => a.ShopId == shop.ShopId && a.Status == AllocationStatus.Dispatched)
        //        .ToListAsync();

        //    if (!pendingAllocations.Any())
        //        return NotFound(new { message = "No pending allocations found" });

        //    var confirmedAllocations = new List<object>();

        //    foreach (var allocation in pendingAllocations)
        //    {

        //        allocation.Status = AllocationStatus.Completed;

        //        // Update or create stock entry
        //        var existingStock = await _context.RationShopStock
        //            .FirstOrDefaultAsync(s => s.ShopId == allocation.ShopId && s.grain == allocation.grain);

        //        if (existingStock != null)
        //        {
        //            existingStock.AvailableStock += allocation.QuantityAllocated;
        //            existingStock.LastUpdated = DateTime.Now;
        //        }
        //        else
        //        {
        //            var newStock = new RationShopStock
        //            {
        //                ShopId = allocation.ShopId,
        //                grain = allocation.grain,
        //                AvailableStock = allocation.QuantityAllocated,
        //                LastUpdated = DateTime.Now
        //            };
        //            _context.RationShopStock.Add(newStock);
        //        }

        //        confirmedAllocations.Add(new
        //        {
        //            allocationId = allocation.AllocationId,
        //            grain = allocation.grain.ToString(),
        //            quantityAdded = allocation.QuantityAllocated,
        //            monthYear = allocation.MonthYear
        //        });
        //    }

        //    await _context.SaveChangesAsync();

        //    return Ok(new
        //    {
        //        message = $"{pendingAllocations.Count} allocations confirmed successfully",
        //        confirmedCount = pendingAllocations.Count,
        //        allocations = confirmedAllocations
        //    });
        //}

        //[Authorize (Roles ="SHOPKEEPER")]
        //[HttpPost("send-stock-otp")]
        //public async Task<IActionResult> SendStockOtp()
        //{
        //    // 1. Get shopkeeperId from JWT
        //    int shopkeeperId = int.Parse(
        //        User.FindFirstValue(ClaimTypes.NameIdentifier)
        //    );

        //    // 2. Get shopkeeper details
        //    var shopkeeper = await _context.Users
        //        .FirstOrDefaultAsync(u => u.UserId == shopkeeperId);

        //    if (shopkeeper == null)
        //        return Unauthorized();

        //    // 3. Generate OTP
        //    var otpValue = new Random().Next(100000, 999999).ToString();

        //    var otpEntry = new otp
        //    {
        //        ShopkeeperId = shopkeeperId,
        //        Otp = otpValue,
        //        ExpiryTime = DateTime.Now.AddMinutes(5),
        //        IsUsed = false,
        //        CreatedAt = DateTime.Now
        //    };


        //    _context.otps.Add(otpEntry);
        //    await _context.SaveChangesAsync();


        //    await _emailotp.SendotpAsync(
        //        shopkeeper.Email,
        //        "Stock Approval OTP",
        //        $"Your OTP for stock approval is {otpValue}. It is valid for 5 minutes."
        //    );

        //    return Ok(new
        //    {
        //        message = "OTP sent successfully to registered email"
        //    });
        //}


        //[HttpPut("confirm-stock-with-otp")]
        //public async Task<IActionResult> ConfirmStockWithOtp(VerifyOtpdto dto)
        //{
        //    int shopkeeperId = int.Parse(
        //        User.FindFirstValue(ClaimTypes.NameIdentifier)
        //    );

        //    var otpEntry = await _context.otps
        //        .Where(o => o.ShopkeeperId == shopkeeperId
        //                 && o.Otp == dto.Otp
        //                 && !o.IsUsed
        //                 && o.ExpiryTime >= DateTime.Now)
        //        .OrderByDescending(o => o.CreatedAt)
        //        .FirstOrDefaultAsync();

        //    if (otpEntry == null)
        //        return BadRequest(new { message = "Invalid or expired OTP" });

        //    otpEntry.IsUsed = true;


        //    var shop = await _context.RationShops
        //        .FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

        //    if (shop == null)
        //        return NotFound(new { message = "Shop not found" });

        //    var pendingAllocations = await _context.StockAllocations
        //        .Where(a => a.ShopId == shop.ShopId && a.Status == AllocationStatus.Dispatched)
        //        .ToListAsync();

        //    if (!pendingAllocations.Any())
        //        return BadRequest(new { message = "No pending allocations" });

        //    foreach (var allocation in pendingAllocations)
        //    {
        //        allocation.Status = AllocationStatus.Completed;

        //        var stock = await _context.RationShopStock
        //            .FirstOrDefaultAsync(s => s.ShopId == allocation.ShopId && s.grain == allocation.grain);

        //        if (stock != null)
        //        {
        //            stock.AvailableStock += allocation.QuantityAllocated;
        //            stock.LastUpdated = DateTime.Now;
        //        }
        //        else
        //        {
        //            _context.RationShopStock.Add(new RationShopStock
        //            {
        //                ShopId = allocation.ShopId,
        //                grain = allocation.grain,
        //                AvailableStock = allocation.QuantityAllocated,
        //                LastUpdated = DateTime.Now
        //            });
        //        }
        //    }

        //    await _context.SaveChangesAsync();

        //    return Ok(new { message = "Stock confirmed successfully" });
        //}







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

        [HttpPost("distribute-ration")]
        public async Task<IActionResult> DistributeRation(DistributeRationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 🔹 OTP VERIFICATION
            var otpEntry = await _context.otps
                .Where(o => o.CardNumber == dto.CardNumber
                    && o.Otp == dto.Otp
                    && !o.IsUsed
                    && o.ExpiryTime >= DateTime.Now)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            if (otpEntry == null)
                return BadRequest(new { message = "Invalid or expired OTP" });

            var rationCard = await _context.RationCards
                .Include(r => r.Shop)
                .Include(r => r.Citizen)
                .FirstOrDefaultAsync(r => r.CardNumber == dto.CardNumber);

            if (rationCard == null)
                return NotFound("Ration card not found");

            if (rationCard.Status != RationCardStatus.Verified)
                return BadRequest("Ration card not verified");

            var currentMonth = DateTime.Now.ToString("yyyy-MM");
            var successfulDistributions = new List<(GrainType grain, double quantity)>();
            var errors = new List<string>();

            foreach (var grainType in dto.Grains)
            {
                var trimmedCardNumber = dto.CardNumber.Trim();
                
                // 🔹 ROBUST RESTRICTION CHECK (Current Month OR Last 30 Days)
                var lastDistribution = await _context.RationDistributionLogs
                    .Where(l => l.CardNumber.Trim() == trimmedCardNumber 
                           && l.grain == grainType 
                           && l.Status == DistributionStatus.Success)
                    .OrderByDescending(l => l.DistributionDate)
                    .FirstOrDefaultAsync();

                if (lastDistribution != null)
                {
                    // Check if already taken in current calendar month
                    if (lastDistribution.DistributionMonth == currentMonth)
                    {
                        errors.Add($"{grainType} has already been distributed for this month ({currentMonth}).");
                        continue;
                    }

                    // Check if within 30-day window (as per user example)
                    if ((DateTime.Now - lastDistribution.DistributionDate).TotalDays < 30)
                    {
                        errors.Add($"{grainType} was distributed recently on {lastDistribution.DistributionDate.ToShortDateString()}. Please wait 30 days.");
                        continue;
                    }
                }

                var entitlement = await _context.MonthlyEntitlements
                    .FirstOrDefaultAsync(e => e.grain == grainType);

                if (entitlement == null)
                {
                    errors.Add($"Monthly entitlement not set for {grainType}.");
                    continue;
                }

                decimal requiredQuantity = entitlement.QuantityPerPerson * rationCard.FamilyMemberCount;

                var shopStock = await _context.RationShopStock
                    .FirstOrDefaultAsync(s => s.ShopId == rationCard.ShopId && s.grain == grainType);

                if (shopStock == null || shopStock.AvailableStock < requiredQuantity)
                {
                    errors.Add($"Insufficient stock for {grainType}.");
                    continue;
                }

                // Log distribution
                var distributionLog = new RationDistributionLogs
                {
                    CardNumber = dto.CardNumber,
                    ShopId = rationCard.ShopId,
                    grain = grainType,
                    QuantityGiven = requiredQuantity,
                    DistributionMonth = DateTime.Now.ToString("yyyy-MM"),
                    DistributionDate = DateTime.Now,
                    Status = DistributionStatus.Success
                };

                shopStock.AvailableStock -= requiredQuantity;
                shopStock.LastUpdated = DateTime.Now;

                _context.RationDistributionLogs.Add(distributionLog);
                successfulDistributions.Add((grainType, (double)requiredQuantity));
            }

            if (!successfulDistributions.Any())
            {
                return BadRequest(new { message = "No distribution performed.", details = errors });
            }

            otpEntry.IsUsed = true;
            await _context.SaveChangesAsync();

            // Send summary email
            string month = DateTime.Now.ToString("MMMM yyyy");
            string shopName = rationCard.Shop?.ShopName ?? "Government Ration Shop";
            string citizenEmail = rationCard.Citizen.Email;

            await _emailotp.SendDistributionReceiptEmail(
                citizenEmail,
                successfulDistributions,
                shopName,
                month
            );

            return Ok(new
            {
                message = "Ration distributed successfully",
                distributions = successfulDistributions.Select(d => new { grain = d.grain.ToString(), quantity = d.quantity }),
                errors = errors.Any() ? errors : null,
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

        // otp method 
        [HttpPost("generate-otp")]
        public async Task<IActionResult> GenerateOtp([FromBody] GenerateOtpDto request)
        {
            // Generate 6 digit OTP
            var otpValue = new Random().Next(100000, 999999).ToString();

            // Create OTP entry
            var otpEntry = new otp
            {
                ShopkeeperId = request.ShopkeeperId,
                CitizenEmail = request.CitizenEmail,
                CardNumber = request.CardNumber,
                Otp = otpValue,
                CreatedAt = DateTime.Now,
                ExpiryTime = DateTime.Now.AddMinutes(5),
                IsUsed = false
            };

            _context.otps.Add(otpEntry);
            await _context.SaveChangesAsync();

            // 3. Send OTP Email
            await _emailotp.SendOtpEmail(request.CitizenEmail, otpValue);

            return Ok(new { message = "OTP generated and sent successfully" });
        }





    }
}