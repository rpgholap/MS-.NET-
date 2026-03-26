using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DummyController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public DummyController(ApplicationDbContext contex)
        {
            this.context = contex;
        }


        // new user creation 
        [HttpPost]
        public async Task<IActionResult> CreateUser(User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            context.Users.Add(user);
            await context.SaveChangesAsync();


            // to add shopkeeper by admin when shopkeeper already exist in db record 
            return CreatedAtAction(nameof(GetUserById), new { id = user.UserId }, user);
        }

        //getting user by id 
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await context.Users.FindAsync(id);

            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }


    }
}
