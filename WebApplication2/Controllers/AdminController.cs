using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DTO;
using WebApplication2.Data;
using WebApplication2.DTO;
using WebApplication2.Enums;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    //[Authorize(Roles = "ADMIN")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all active shopkeepers
        [HttpGet("shopkeeper-list")]
        public async Task<IActionResult> GetAllShopkeepers()
        {
            var shopkeepers = await _context.Users
                .Where(u => u.Role == UserRole.SHOPKEEPER && u.Status == UserStatus.Active)
                .Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Email,
                    Status = u.Status.ToString(),
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(shopkeepers);
        }

        // Get pending shopkeepers
        [HttpGet("pending-shopkeeper-list")]
        public async Task<IActionResult> GetPendingShopkeepers()
        {
            var pending = await _context.Users
                .Where(u => u.Role == UserRole.SHOPKEEPER && u.Status == UserStatus.Inactive)
                .Select(u => new
                {
                    u.UserId,
                    u.Name,
                    u.Email,
                    Status = u.Status.ToString(),
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(pending);
        }

        // Approve shopkeeper
        [HttpPut("approve/{shopkeeperId}")]
        public async Task<IActionResult> ApproveShopkeeper(int shopkeeperId)
        {
            var shopkeeper = await _context.Users.FindAsync(shopkeeperId);

            if (shopkeeper == null || shopkeeper.Role != UserRole.SHOPKEEPER)
                return NotFound(new { message = "Shopkeeper not found" });

            shopkeeper.Status = UserStatus.Active;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Shopkeeper approved successfully" });
        }

        [HttpPut("suspend/{shopkeeperId}")]
        public async Task<IActionResult> SuspendShopkeeper(int shopkeeperId)
        {
            var shopkeeper = await _context.Users.FindAsync(shopkeeperId);

            if (shopkeeper == null || shopkeeper.Role != UserRole.SHOPKEEPER)
                return NotFound(new { message = "Shopkeeper not found" });

            var shop = await _context.RationShops.FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

            if (shop == null)
                return NotFound(new { message = "Shop not found for this shopkeeper" });

            string actionMessage;

            if (shop.Status == ShopStatus.Suspended && shopkeeper.Status == UserStatus.Suspended)
            {
                shopkeeper.Status = UserStatus.Active;
                shop.Status = ShopStatus.Active;
                actionMessage = "Shopkeeper activated successfully";
            }
            else
            {
                shopkeeper.Status = UserStatus.Suspended;
                shop.Status = ShopStatus.Suspended;
                actionMessage = "Shopkeeper suspended successfully";
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = actionMessage });
        }


        // Create shop for shopkeeper
        [HttpPost("create-shop/{shopkeeperId}")]
        public async Task<IActionResult> CreateShopForShopkeeper(int shopkeeperId, GetShopApprovaldto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var shopkeeper = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == shopkeeperId
                    && u.Role == UserRole.SHOPKEEPER
                    && u.Status == UserStatus.Active);

            if (shopkeeper == null)
                return NotFound(new { message = "Shopkeeper not found or not active" });

            var existingShop = await _context.RationShops
                .FirstOrDefaultAsync(s => s.ShopkeeperId == shopkeeperId);

            if (existingShop != null)
                return BadRequest(new { message = "Shop already exists for this shopkeeper" });

            var shop = new RationShop
            {
                ShopName = dto.ShopName,
                Location = dto.Location,
                ShopkeeperId = shopkeeperId,
                Status = ShopStatus.Active
            };

            _context.RationShops.Add(shop);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Shop created successfully",
                shop
            });
        }

        // Get all shops
        [HttpGet("all-shops")]
        public async Task<IActionResult> GetAllShops()
        {
            var shops = await _context.RationShops
                .Include(s => s.Shopkeeper)
                .Select(s => new
                {
                    s.ShopId,
                    s.ShopName,
                    s.Location,
                    ShopkeeperName = s.Shopkeeper.Name,
                    ShopkeeperId = s .ShopkeeperId,
                    ShopkeeperEmail = s.Shopkeeper.Email,
                    Status = s.Status.ToString(),
                    s.CreatedAt
                })
                .ToListAsync();

            return Ok(shops);
        }

        // Allocate stock
        [HttpPost("allocate")]
        public async Task<IActionResult> AllocateStock(StockAllocationCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            var admin = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.AdminEmail
                    && u.Password == dto.AdminPassword
                    && u.Role == UserRole.ADMIN
                    && u.Status == UserStatus.Active);

            if (admin == null)
                return Unauthorized(new { message = "Invalid admin credentials" });

            
            var shop = await _context.RationShops.FindAsync(dto.ShopId);
            if (shop == null)
                return NotFound(new { message = "Shop not found" });

            var allocation = new StockAllocation
            {
                ShopId = dto.ShopId,
                MonthYear = dto.MonthYear,
                grain = dto.Grain,
                QuantityAllocated = dto.QuantityAllocated,
                AllocatedBy = admin.UserId,
                Status = AllocationStatus.Completed
            };

            _context.StockAllocations.Add(allocation);
            var shopStock = await _context.RationShopStock
            .FirstOrDefaultAsync(s =>
                s.ShopId == dto.ShopId &&
                s.grain == dto.Grain);

            if (shopStock != null)
            {
                // Update existing stock
                shopStock.AvailableStock += dto.QuantityAllocated;
                _context.RationShopStock.Update(shopStock);
            }
            else
            {
                // Insert new stock row
                shopStock = new RationShopStock
                {
                    ShopId = dto.ShopId,
                    grain = dto.Grain,
                    AvailableStock = dto.QuantityAllocated
                };

                _context.RationShopStock.Add(shopStock);
            }


            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Stock allocated successfully",
                allocation = new
                {
                    allocation.AllocationId,
                    allocation.ShopId,
                    ShopName = shop.ShopName,
                    allocation.MonthYear,
                    Grain = allocation.grain.ToString(),
                    allocation.QuantityAllocated,
                    AllocatedBy = admin.Name,
                    Status = allocation.Status.ToString(),
                    allocation.AllocatedDate
                }
            });
        }

        
        [HttpGet("allocation-details")]
        public async Task<IActionResult> GetAllAllocations()
        {
            var allocations = await _context.StockAllocations
                .Include(a => a.Shop)
                .Include(a => a.Admin)
                .Select(a => new
                {
                    a.AllocationId,
                    a.ShopId,
                    ShopName = a.Shop.ShopName,
                    a.MonthYear,
                    Grain = a.grain.ToString(),
                    a.QuantityAllocated,
                    Status = a.Status.ToString(),
                    AllocatedBy = a.Admin.Name,
                    a.AllocatedDate
                })
                .OrderByDescending(a => a.AllocatedDate)
                .ToListAsync();

            return Ok(allocations);
        }

        
        //[HttpGet("shop/{shopId}/{monthYear}")]
        //public async Task<IActionResult> GetByShop(int shopId, string monthYear)
        //{
        //    var allocations = await _context.StockAllocations
        //        .Where(x => x.ShopId == shopId && x.MonthYear == monthYear)
        //        .Select(x => new
        //        {
        //            x.AllocationId,
        //            Grain = x.grain.ToString(),
        //            x.QuantityAllocated,
        //            Status = x.Status.ToString(),
        //            x.AllocatedDate
        //        })
        //        .ToListAsync();

        //    return Ok(allocations);
        //}

        // Create monthly entitlement
        [HttpPost("create-entitlement")]
        public async Task<IActionResult> CreateEntitlement(MonthlyEntitlementdto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var existing = await _context.MonthlyEntitlements
                .FirstOrDefaultAsync(e => e.grain == dto.grain);

            if (existing != null)
                return BadRequest(new { message = $"Entitlement for {dto.grain} already exists." });


            var entitlement = new MonthlyEntitlement
            {
                grain = dto.grain,
                QuantityPerPerson = dto.QuantityPerPerson
            };

            _context.MonthlyEntitlements.Add(entitlement);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Entitlement created successfully"
            });
        }

        // Get all entitlements
        [HttpGet("entitlements")]
        public async Task<IActionResult> GetAllEntitlements()
        {
            var entitlements = await _context.MonthlyEntitlements
                .Select(e => new
                {
                    e.EntitlementId,
                    Grain = e.grain.ToString(),
                    e.QuantityPerPerson
                })
                .ToListAsync();

            return Ok(entitlements);
        }


     


        [HttpPut("update-entitlement/")]
        public async Task<IActionResult> UpdateEntitlement(MonthlyEntitlementdto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entitlement = await _context.MonthlyEntitlements
                .FirstOrDefaultAsync(e => e.grain == dto.grain);

            if (entitlement == null)
                return NotFound(new { message = $"Entitlement for {dto.grain} not found" });

  
            // Update the quantity
            entitlement.QuantityPerPerson = dto.QuantityPerPerson;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Entitlement updated successfully",
                changes = new
                {
                    grain = dto.grain.ToString(),
                    newQuantity = dto.QuantityPerPerson
                }
            });
        }

        // Get all families
        [HttpGet("all-families")]
        public async Task<IActionResult> GetAllFamilies()
        {
            var families = await _context.RationCards
                .Include(r => r.Citizen)
                .Include(r => r.Shop)
                .Select(r => new
                {
                    r.CardNumber,
                    r.HeadOfFamilyName,
                    r.FamilyMemberCount,
                    r.Address,
                    ShopName = r.Shop.ShopName,
                    CitizenName = r.Citizen.Name,
                    CitizenEmail = r.CitizenEmail,
                    Status = r.Status.ToString(),
                    r.IssueDate
                })
                .ToListAsync();

            return Ok(families);
        }

        // Get distribution logs
        [HttpGet("distribution-logs")]
        public async Task<IActionResult> GetAllDistributionLogs()
        {
            var logs = await _context.RationDistributionLogs
                .Include(d => d.RationCard)
                .Include(d => d.Shop)
                .Select(d => new
                {
                    d.DistributionId,
                    d.CardNumber,
                    HeadOfFamily = d.RationCard.HeadOfFamilyName,
                    ShopName = d.Shop.ShopName,
                    Grain = d.grain.ToString(),
                    d.QuantityGiven,
                    d.DistributionMonth,
                    d.DistributionDate,
                    Status = d.Status.ToString()
                })
                .OrderByDescending(d => d.DistributionDate)
                .ToListAsync();

            return Ok(logs);
        }
    }
}