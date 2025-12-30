using ApiMiniApp.Data;
using ApiMiniApp.Events;
using ApiMiniApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiMiniApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public EventsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetEvents()
    {
        var events = await _dbContext.Events.ToListAsync();
        return Ok(events);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetEvent(int id)
    {
        var evt = await _dbContext.Events.FindAsync(id);
        if (evt == null) return NotFound();
        return Ok(evt);
    }

    [HttpPost]
    public async Task<IActionResult> CreateEvent([FromBody] CreateEventsDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (dto.Date <= DateTime.UtcNow)
        {
            return BadRequest("Date must be in the future.");
        }

        var newEvent = new Event
        {
            Title = dto.Title,
            Description = dto.Description,
            Date = dto.Date,
            Location = dto.Location,
            BannerImageUrl = dto.BannerImageUrl
        };

        _dbContext.Events.Add(newEvent);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEvent), new { id = newEvent.Id }, newEvent);
    }
}



