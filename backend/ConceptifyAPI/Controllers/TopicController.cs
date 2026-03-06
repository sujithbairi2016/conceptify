using Microsoft.AspNetCore.Mvc;
using ConceptifyAPI.Services;

namespace ConceptifyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TopicController : ControllerBase
    {
        private readonly DatabaseService _dbService;

        public TopicController(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query, [FromQuery] int limit = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return BadRequest(new { message = "Search query is required" });

                var topics = await _dbService.SearchTopics(query, limit);
                return Ok(topics);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTopic(int id)
        {
            try
            {
                var topic = await _dbService.GetTopicDetails(id);
                if (topic == null)
                    return NotFound(new { message = "Topic not found" });

                return Ok(topic);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{id}/flashcards")]
        public async Task<IActionResult> GetFlashcards(int id)
        {
            try
            {
                var flashcards = await _dbService.GetFlashcards(id);
                return Ok(flashcards);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{id}/forum")]
        public async Task<IActionResult> GetForumPosts(int id, [FromQuery] int limit = 10)
        {
            try
            {
                var posts = await _dbService.GetForumPosts(id, limit);
                return Ok(posts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
