using Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers
{
    public class UserEventsController(AppDbContext context) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<List<UserEvent>>> GetUserEvents() {
            return await context.UserEvents.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserEvent>> GetUserEventById(string id)
        {
            var userEvent = await context.UserEvents.FindAsync(id);
            if (userEvent == null) return NotFound();

            return userEvent;
        }
    }
}
