using Microsoft.AspNetCore.Mvc;
using BlazorApp3.Models;
using BlazorApp3.Services;

namespace BlazorApp3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LearningController : ControllerBase
    {
        private readonly LearningService _learningService;

        public LearningController(LearningService learningService)
        {
            _learningService = learningService;
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] LearningEntry entry)
        {
            if (string.IsNullOrWhiteSpace(entry.Username))
                return BadRequest("Username is required");

            await _learningService.SaveEntryAsync(entry);
            return Ok("Entry saved successfully");
        }

        [HttpGet("{username}")]
        public async Task<ActionResult<List<LearningEntry>>> GetHistory(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return BadRequest("Username is required");

            var entries = await _learningService.GetEntriesAsync(username);
            return Ok(entries);
        }
    }
}
