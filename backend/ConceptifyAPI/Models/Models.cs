namespace ConceptifyAPI.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? PasswordHash { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Mobile { get; set; }
        public int? ClassId { get; set; }
        public string? SchoolName { get; set; }
        public string? City { get; set; }
        public string? ParentEmail { get; set; }
        public string? ParentMobile { get; set; }
        public string? AuthProvider { get; set; }
        public string? FirebaseUid { get; set; }
        public string? GoogleId { get; set; }
        public string? FacebookId { get; set; }
        public byte[]? ProfileImage { get; set; }
        public string? ProfileImageType { get; set; }
        public DateTime? Dob { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsEmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastLogin { get; set; }
    }

    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string AuthProvider { get; set; } = "Forms";
        public string? FirebaseUid { get; set; }
        public string? GoogleId { get; set; }
        public string? FacebookId { get; set; }
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string? ProfileImageBase64 { get; set; }
    }

    public class UpdateProfileRequest
    {
        public string FullName { get; set; } = string.Empty;
        public int? ClassId { get; set; }
        public string? SchoolName { get; set; }
        public string? City { get; set; }
        public string? Mobile { get; set; }
        public string? ParentEmail { get; set; }
        public string? ParentMobile { get; set; }
    }

    public class Topic
    {
        public int TopicId { get; set; }
        public string TopicName { get; set; } = string.Empty;
        public string? Definition { get; set; }
        public string? Explanation { get; set; }
        public string? ExtendedUnderstanding { get; set; }
        public string[]? Keywords { get; set; }
        public string? DifficultyLevel { get; set; }
        public int ChapterId { get; set; }
        public string? ChapterName { get; set; }
        public string? SubjectName { get; set; }
    }

    public class Flashcard
    {
        public int FlashcardId { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public string? Hint { get; set; }
        public string? DifficultyLevel { get; set; }
    }

    public class Quiz
    {
        public int QuizId { get; set; }
        public string QuizName { get; set; } = string.Empty;
        public string? QuizType { get; set; }
        public int? DurationMinutes { get; set; }
        public int? TotalMarks { get; set; }
    }

    public class QuizQuestion
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string? QuestionType { get; set; }
        public string? OptionA { get; set; }
        public string? OptionB { get; set; }
        public string? OptionC { get; set; }
        public string? OptionD { get; set; }
        public string CorrectAnswer { get; set; } = string.Empty;
        public int Marks { get; set; }
    }

    public class QuizSubmission
    {
        public int QuizId { get; set; }
        public int Score { get; set; }
        public int TotalMarks { get; set; }
        public int TimeTaken { get; set; }
    }

    public class ForumPost
    {
        public int PostId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int LikesCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateForumPostRequest
    {
        public int TopicId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    public class Board
    {
        public int BoardId { get; set; }
        public string BoardCode { get; set; } = string.Empty;
        public string BoardName { get; set; } = string.Empty;
    }

    public class Class
    {
        public int ClassId { get; set; }
        public int ClassNumber { get; set; }
        public string ClassName { get; set; } = string.Empty;
    }

    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
    }

    public class Chapter
    {
        public int ChapterId { get; set; }
        public int ChapterNumber { get; set; }
        public string ChapterName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal? EstimatedHours { get; set; }
    }

    public class ForgotPasswordRequest
    {
        public string Email { get; set; } = string.Empty;
        public DateTime Dob { get; set; }
        public string Mobile { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        public int UserId { get; set; }
        public string NewPassword { get; set; } = string.Empty;
    }
}
