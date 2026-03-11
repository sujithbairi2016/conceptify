using Microsoft.AspNetCore.Mvc;
using ConceptifyAPI.Models;
using ConceptifyAPI.Services;
using BCrypt.Net;

namespace ConceptifyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly DatabaseService _dbService;
        private readonly JwtService _jwtService;
        private readonly LoggerService _logger;

        public AuthController(DatabaseService dbService, JwtService jwtService, LoggerService logger)
        {
            _dbService = dbService;
            _jwtService = jwtService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            try
            {
                string? passwordHash = null;
                if (request.AuthProvider == "Forms" || request.AuthProvider == "Email")
                {
                    passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                }

                var user = await _dbService.RegisterUser(request, passwordHash!);
                if (user == null)
                {
                    await _logger.LogAction("Anonymous", "Register Failed", "/api/auth/register", new { email = request.Email }, ipAddress);
                    return BadRequest(new { message = "Registration failed" });
                }

                var token = _jwtService.GenerateToken(user.UserId, user.Email, user.FullName);
                await _logger.LogAction(user.UserId.ToString(), "Register Success", "/api/auth/register", new { email = user.Email, provider = request.AuthProvider }, ipAddress);
                return Ok(new { userId = user.UserId, email = user.Email, fullName = user.FullName, token });
            }
            catch (Exception ex)
            {
                await _logger.LogError("Anonymous", "Register Exception", ex.Message, ex.StackTrace);
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            try
            {
                var user = await _dbService.LoginUser(request.Email);
                if (user == null || !user.IsActive)
                {
                    await _logger.LogAction("Anonymous", "Login Failed - Invalid User", "/api/auth/login", new { email = request.Email }, ipAddress);
                    return Unauthorized(new { message = "Invalid credentials" });
                }

                if (user.AuthProvider == "Forms" || user.AuthProvider == "Email")
                {
                    if (user.PasswordHash == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                    {
                        await _logger.LogAction(user.UserId.ToString(), "Login Failed - Invalid Password", "/api/auth/login", new { email = request.Email }, ipAddress);
                        return Unauthorized(new { message = "Invalid credentials" });
                    }
                }

                var token = _jwtService.GenerateToken(user.UserId, user.Email, user.FullName);
                var response = new LoginResponse
                {
                    UserId = user.UserId,
                    Email = user.Email,
                    FullName = user.FullName,
                    Token = token,
                    ProfileImageBase64 = user.ProfileImage != null ? Convert.ToBase64String(user.ProfileImage) : null
                };

                await _logger.LogAction(user.UserId.ToString(), "Login Success", "/api/auth/login", new { email = user.Email }, ipAddress);
                return Ok(response);
            }
            catch (Exception ex)
            {
                await _logger.LogError("Anonymous", "Login Exception", ex.Message, ex.StackTrace);
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("social-login")]
        public async Task<IActionResult> SocialLogin([FromBody] RegisterRequest request)
        {
            try
            {
                var user = await _dbService.LoginUser(request.Email);
                if (user == null)
                {
                    user = await _dbService.RegisterUser(request, null!);
                    if (user == null)
                        return BadRequest(new { message = "Social login failed" });
                }

                var token = _jwtService.GenerateToken(user.UserId, user.Email, user.FullName);
                return Ok(new { userId = user.UserId, email = user.Email, fullName = user.FullName, token });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            try
            {
                var user = await _dbService.VerifyForgotPassword(request.Email, request.Dob, request.Mobile);
                if (user == null)
                {
                    await _logger.LogAction("Anonymous", "Forgot Password Failed", "/api/auth/forgot-password", new { email = request.Email }, ipAddress);
                    return BadRequest(new { message = "Email, date of birth, and mobile number do not match our records" });
                }

                await _logger.LogAction(user.UserId.ToString(), "Forgot Password Verified", "/api/auth/forgot-password", new { email = user.Email }, ipAddress);
                return Ok(new { userId = user.UserId, fullName = user.FullName, message = "Verification successful" });
            }
            catch (Exception ex)
            {
                await _logger.LogError("Anonymous", "Forgot Password Exception", ex.Message, ex.StackTrace);
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            try
            {
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
                var success = await _dbService.ResetPassword(request.UserId, passwordHash);
                
                if (!success)
                {
                    await _logger.LogAction(request.UserId.ToString(), "Reset Password Failed", "/api/auth/reset-password", null, ipAddress);
                    return BadRequest(new { message = "Password reset failed" });
                }

                await _logger.LogAction(request.UserId.ToString(), "Reset Password Success", "/api/auth/reset-password", null, ipAddress);
                return Ok(new { message = "Password reset successful" });
            }
            catch (Exception ex)
            {
                await _logger.LogError(request.UserId.ToString(), "Reset Password Exception", ex.Message, ex.StackTrace);
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
