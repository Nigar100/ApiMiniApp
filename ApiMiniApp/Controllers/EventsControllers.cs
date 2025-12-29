using ApiMiniApp.Data;
using ApiMiniApp.Events;
using ApiMiniApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiMiniApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EventsControllers (AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await dbContext.Categories.ToListAsync();
        return Ok(categories);
    }

    [HttpPost]
    public async Task<IActionResult> CreateEvent(CreateEventsDto eventsDto)
    {
        var newEvent = new Category
        {
            Name = eventsDto.Name
        };
        dbContext.Categories.Add(newEvent);
        await dbContext.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetCategories),
            new { id = newEvent.Id },
            newEvent);
    }
}



