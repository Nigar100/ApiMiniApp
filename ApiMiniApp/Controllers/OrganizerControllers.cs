using ApiMiniApp.Data;
using ApiMiniApp.Models;
using ApiMiniApp.Organizers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiMiniApp.Controllers
  
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizerController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public OrganizerController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrganizers()
        {
            var organizers = await _dbContext.Organizers.ToListAsync();
            return Ok(organizers);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrganizer(int id)
        {
            var organizer = await _dbContext.Organizers.FindAsync(id);
            if (organizer == null) return NotFound();
            return Ok(organizer);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrganizer([FromBody] CreateOrganizerDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var organizer = new Organizer
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                LogoUrl = dto.LogoUrl
            };

            _dbContext.Organizers.Add(organizer);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrganizer), new { id = organizer.Id }, organizer);
        }
    }
}
