using ApiMiniApp.Data;
using ApiMiniApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiMiniApp.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class Ticketcontroller: ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public Ticketcontroller(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {
            var tickets = await _dbContext.Tickets.Include(t => t.Event).ToListAsync();
            return Ok(tickets);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTicket(int id)
        {
            var ticket = await _dbContext.Tickets.Include(t => t.Event).FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null) return NotFound();
            return Ok(ticket);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] Ticket ticket)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var evt = await _dbContext.Events.FindAsync(ticket.EventId);
            if (evt == null) return BadRequest($"Event with id {ticket.EventId} does not exist.");

            _dbContext.Tickets.Add(ticket);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, ticket);
        }
    }
}
