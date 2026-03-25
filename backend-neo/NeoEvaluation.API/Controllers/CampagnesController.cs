using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoEvaluation.API.Data;
using NeoEvaluation.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NeoEvaluation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampagnesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CampagnesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Campagnes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Campagne>>> GetCampagnes()
        {
            return await _context.Campagnes.ToListAsync();
        }

        // GET: api/Campagnes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Campagne>> GetCampagne(int id)
        {
            var campagne = await _context.Campagnes.FindAsync(id);
            if (campagne == null) return NotFound();
            return campagne;
        }

        // POST: api/Campagnes
        [HttpPost]
        public async Task<ActionResult<Campagne>> PostCampagne(Campagne campagne)
        {
            // Forcer Deadline en UTC
            if (campagne.Deadline.HasValue)
                campagne.Deadline = DateTime.SpecifyKind(campagne.Deadline.Value, DateTimeKind.Utc);

            campagne.Candidates = 0;
            campagne.AvgScore = 0;
            campagne.Progress = 0;
            campagne.Status ??= "Active";

            _context.Campagnes.Add(campagne);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCampagne), new { id = campagne.Id }, campagne);
        }

        // DELETE: api/Campagnes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCampagne(int id)
        {
            var campagne = await _context.Campagnes.FindAsync(id);
            if (campagne == null) return NotFound();

            _context.Campagnes.Remove(campagne);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}