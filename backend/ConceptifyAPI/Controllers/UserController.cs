using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConceptifyAPI.Models;
using ConceptifyAPI.Services;
using System.Security.Claims;

namespace ConceptifyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly DatabaseService _dbService;
        private readonly LoggerService _logger;

        public UserController(DatabaseService dbService, LoggerService logger)
        {
            _dbService = dbService;
            _logger = logger;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var userId = GetUserId();
                await _logger.LogAction(userId.ToString(), "Get Profile", "/api/user/profile", null, HttpContext.Connection.RemoteIpAddress?.ToString());
                var user = await _dbService.GetUserProfile(userId);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                return Ok(new
                {
                    userId = user.UserId,
                    email = user.Email,
                    fullName = user.FullName,
                    mobile = user.Mobile,
                    classId = user.ClassId,
                    schoolName = user.SchoolName,
                    city = user.City,
                    parentEmail = user.ParentEmail,
                    parentMobile = user.ParentMobile,
                    profileImage = user.ProfileImage != null ? Convert.ToBase64String(user.ProfileImage) : null,
                    profileImageType = user.ProfileImageType,
                    createdAt = user.CreatedAt
                });
            }
            catch (Exception ex)
            {
                await _logger.LogError(GetUserId().ToString(), "Get Profile Exception", ex.Message, ex.StackTrace);
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            try
            {
                var userId = GetUserId();
                await _logger.LogAction(userId.ToString(), "Update Profile", "/api/user/profile", request, HttpContext.Connection.RemoteIpAddress?.ToString());
                var success = await _dbService.UpdateProfile(userId, request);
                if (!success)
                    return BadRequest(new { message = "Profile update failed" });

                return Ok(new { message = "Profile updated successfully" });
            }
            catch (Exception ex)
            {
                await _logger.LogError(GetUserId().ToString(), "Update Profile Exception", ex.Message, ex.StackTrace);
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("profile/image")]
        public async Task<IActionResult> UploadProfileImage([FromForm] IFormFile image)
        {
            try
            {
                if (image == null || image.Length == 0)
                    return BadRequest(new { message = "No image provided" });

                if (image.Length > 5 * 1024 * 1024)
                    return BadRequest(new { message = "Image size exceeds 5MB" });

                var userId = GetUserId();
                using var memoryStream = new MemoryStream();
                await image.CopyToAsync(memoryStream);
                var imageData = memoryStream.ToArray();

                await _logger.LogAction(userId.ToString(), "Upload Profile Image", "/api/user/profile/image", new { size = image.Length, type = image.ContentType }, HttpContext.Connection.RemoteIpAddress?.ToString());
                var success = await _dbService.UploadProfileImage(userId, imageData, image.ContentType);
                if (!success)
                    return BadRequest(new { message = "Image upload failed" });

                return Ok(new { message = "Image uploaded successfully", imageBase64 = Convert.ToBase64String(imageData) });
            }
            catch (Exception ex)
            {
                await _logger.LogError(GetUserId().ToString(), "Upload Image Exception", ex.Message, ex.StackTrace);
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
