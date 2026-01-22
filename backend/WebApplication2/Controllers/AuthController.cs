using Microsoft.AspNetCore.Http;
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
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext context;
        //private readonly JwtService jwtService;

        public AuthController(ApplicationDbContext context)
        {
            this.context = context;
            //_wtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(Registerdto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var existingUser = await context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingUser != null)
                return BadRequest(new { message = "Email exixts" });


            //UserStatus initialStatus = dto.Role switch
            //{
            //    UserRole.ADMIN => UserStatus.Active,
            //    UserRole.SHOPKEEPER => UserStatus.Inactive,
            //    UserRole.CITIZEN => UserStatus.Inactive,
            //    _ => UserStatus.Inactive
            //};

            UserStatus initialStatus;
            if (dto.Role == UserRole.CITIZEN)
            {
                initialStatus = UserStatus.Active;
            }
            else if (dto.Role == UserRole.ADMIN) 
            {
                initialStatus = UserStatus.Active;

            }
            else
            {
                initialStatus = UserStatus.Inactive;
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password,
                Role = dto.Role,
                Status = initialStatus,
                CreatedAt = DateTime.Now
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            return Ok(new
            {
                message = "Registration successful",
                user = new
                {
                    user.UserId,
                    user.Name,
                    user.Email,
                    Role = user.Role.ToString(),
                    Status = user.Status.ToString()
                }
            });
        }

        //[HttpPost("login")]
        //public async Task<IActionResult> Login(Logindto dto)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var user = await context.Users
        //        .FirstOrDefaultAsync(u => u.Email == dto.Email && u.Password == dto.Password);

        //    if (user == null)
        //        return Unauthorized(new { message = "Invalid email or password" });

        //    if (user.Status == UserStatus.Suspended)
        //        return Unauthorized(new { message = "Your account has been suspended. Contact admin." });

        //    if (user.Status == UserStatus.Inactive && user.Role != UserRole.CITIZEN)
        //        return Unauthorized(new { message = "Your account is pending approval" });

        //    var token = _jwtService.GenerateToken(user);

        //    return Ok(new
        //    {
        //        message = "Login successful",
        //        token,
        //        user = new
        //        {
        //            user.UserId,
        //            user.Name,
        //            user.Email,
        //            Role = user.Role.ToString(),
        //            Status = user.Status.ToString()
        //        }
        //    });

        //   }
    }
}









