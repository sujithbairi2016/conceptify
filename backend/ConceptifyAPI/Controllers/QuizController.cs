using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConceptifyAPI.Models;
using ConceptifyAPI.Services;
using System.Security.Claims;

namespace ConceptifyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuizController : ControllerBase
    {
        private readonly DatabaseService _dbService;

        public QuizController(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        [HttpGet("chapter/{chapterId}")]
        public async Task<IActionResult> GetQuiz(int chapterId)
        {
            try
            {
                var quiz = await _dbService.GetQuiz(chapterId);
                if (quiz == null)
                    return NotFound(new { message = "Quiz not found" });

                return Ok(quiz);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{quizId}/questions")]
        public async Task<IActionResult> GetQuestions(int quizId)
        {
            try
            {
                var questions = await _dbService.GetQuizQuestions(quizId);
                return Ok(questions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("submit")]
        [Authorize]
        public async Task<IActionResult> SubmitQuiz([FromBody] QuizSubmission submission)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userId = int.Parse(userIdClaim ?? "0");

                var attemptId = await _dbService.SubmitQuiz(userId, submission);
                return Ok(new { attemptId, message = "Quiz submitted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
