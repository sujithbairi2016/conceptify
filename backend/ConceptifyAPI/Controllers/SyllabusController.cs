using Microsoft.AspNetCore.Mvc;
using ConceptifyAPI.Services;

namespace ConceptifyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SyllabusController : ControllerBase
    {
        private readonly DatabaseService _dbService;

        public SyllabusController(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        [HttpGet("boards")]
        public async Task<IActionResult> GetBoards()
        {
            try
            {
                var boards = await _dbService.GetBoards();
                return Ok(boards);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("boards/{boardId}/classes")]
        public async Task<IActionResult> GetClasses(int boardId)
        {
            try
            {
                var classes = await _dbService.GetClasses(boardId);
                return Ok(classes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("classes/{classId}/subjects")]
        public async Task<IActionResult> GetSubjects(int classId)
        {
            try
            {
                var subjects = await _dbService.GetSubjects(classId);
                return Ok(subjects);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("subjects/{subjectId}/chapters")]
        public async Task<IActionResult> GetChapters(int subjectId)
        {
            try
            {
                var chapters = await _dbService.GetChapters(subjectId);
                return Ok(chapters);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
