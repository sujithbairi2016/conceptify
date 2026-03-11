using Npgsql;
using ConceptifyAPI.Models;
using System.Data;
using Microsoft.Extensions.Logging;

namespace ConceptifyAPI.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;
        private readonly ILogger<DatabaseService> _logger;

        public DatabaseService(IConfiguration configuration, ILogger<DatabaseService> logger)
        {
            _logger = logger;
            var environment = configuration["DatabaseEnvironment"] ?? "local";
            
            _logger.LogInformation($"DatabaseEnvironment setting: '{environment}'");
            
            var connStr = environment.Equals("render", StringComparison.OrdinalIgnoreCase)
                ? configuration.GetConnectionString("Render") 
                : configuration.GetConnectionString("Local");
            
            _connectionString = connStr ?? configuration.GetConnectionString("DefaultConnection") ?? "Host=localhost;Database=conceptify;Username=postgres;Password=Suj!Madh8";
            
            var maskedConnStr = MaskPassword(_connectionString);
            _logger.LogInformation($"DatabaseService initialized - Environment: {environment}, Connection: {maskedConnStr}");
        }

        private string MaskPassword(string connectionString)
        {
            var parts = connectionString.Split(';');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Trim().StartsWith("Password=", StringComparison.OrdinalIgnoreCase))
                {
                    parts[i] = "Password=****";
                }
            }
            return string.Join(";", parts);
        }

        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        // Authentication Methods
        public async Task<User?> RegisterUser(RegisterRequest request, string passwordHash)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_register_user(@email, @password_hash, @full_name, @auth_provider, @firebase_uid, @google_id, @facebook_id)", conn);
            cmd.Parameters.AddWithValue("email", request.Email);
            cmd.Parameters.AddWithValue("password_hash", passwordHash ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("full_name", request.FullName);
            cmd.Parameters.AddWithValue("auth_provider", request.AuthProvider);
            cmd.Parameters.AddWithValue("firebase_uid", request.FirebaseUid ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("google_id", request.GoogleId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("facebook_id", request.FacebookId ?? (object)DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User
                {
                    UserId = reader.GetInt32(0),
                    Email = reader.GetString(1),
                    FullName = reader.GetString(2),
                    CreatedAt = reader.GetDateTime(3)
                };
            }
            return null;
        }

        public async Task<User?> LoginUser(string email)
        {
            _logger.LogInformation($"LoginUser called for email: {email}");
            try
            {
                using var conn = GetConnection();
                _logger.LogInformation($"Opening database connection...");
                await conn.OpenAsync();
                _logger.LogInformation($"Database connection opened successfully");
                
                using var cmd = new NpgsqlCommand("SELECT * FROM sp_login_user(@email)", conn);
                cmd.Parameters.AddWithValue("email", email);
                _logger.LogInformation($"Executing sp_login_user for {email}");

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    _logger.LogInformation($"User found: {email}");
                    return new User
                    {
                        UserId = reader.GetInt32(0),
                        Email = reader.GetString(1),
                        PasswordHash = reader.IsDBNull(2) ? null : reader.GetString(2),
                        FullName = reader.GetString(3),
                        AuthProvider = reader.IsDBNull(4) ? null : reader.GetString(4),
                        IsActive = reader.GetBoolean(5),
                        ProfileImage = reader.IsDBNull(6) ? null : (byte[])reader[6]
                    };
                }
                _logger.LogWarning($"User not found: {email}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"LoginUser error for {email}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateProfile(int userId, UpdateProfileRequest request)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT sp_update_profile(@user_id, @full_name, @class_id, @school_name, @city, @mobile, @parent_email, @parent_mobile)", conn);
            cmd.Parameters.AddWithValue("user_id", userId);
            cmd.Parameters.AddWithValue("full_name", request.FullName);
            cmd.Parameters.AddWithValue("class_id", request.ClassId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("school_name", request.SchoolName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("city", request.City ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("mobile", request.Mobile ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("parent_email", request.ParentEmail ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("parent_mobile", request.ParentMobile ?? (object)DBNull.Value);

            var result = await cmd.ExecuteScalarAsync();
            return result != null && (bool)result;
        }

        public async Task<bool> UploadProfileImage(int userId, byte[] imageData, string imageType)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT sp_upload_profile_image(@user_id, @image_data, @image_type)", conn);
            cmd.Parameters.AddWithValue("user_id", userId);
            cmd.Parameters.AddWithValue("image_data", imageData);
            cmd.Parameters.AddWithValue("image_type", imageType);

            var result = await cmd.ExecuteScalarAsync();
            return result != null && (bool)result;
        }

        public async Task<User?> GetUserProfile(int userId)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_user_profile(@user_id)", conn);
            cmd.Parameters.AddWithValue("user_id", userId);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User
                {
                    UserId = reader.GetInt32(0),
                    Email = reader.GetString(1),
                    FullName = reader.GetString(2),
                    Mobile = reader.IsDBNull(3) ? null : reader.GetString(3),
                    ClassId = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                    SchoolName = reader.IsDBNull(6) ? null : reader.GetString(6),
                    City = reader.IsDBNull(7) ? null : reader.GetString(7),
                    ParentEmail = reader.IsDBNull(8) ? null : reader.GetString(8),
                    ParentMobile = reader.IsDBNull(9) ? null : reader.GetString(9),
                    ProfileImage = reader.IsDBNull(10) ? null : (byte[])reader[10],
                    ProfileImageType = reader.IsDBNull(11) ? null : reader.GetString(11),
                    CreatedAt = reader.GetDateTime(12)
                };
            }
            return null;
        }

        // Search Methods
        public async Task<List<Topic>> SearchTopics(string query, int limit = 10)
        {
            var topics = new List<Topic>();
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_search_topics(@query, @limit)", conn);
            cmd.Parameters.AddWithValue("query", query);
            cmd.Parameters.AddWithValue("limit", limit);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                topics.Add(new Topic
                {
                    TopicId = reader.GetInt32(0),
                    TopicName = reader.GetString(1),
                    Definition = reader.IsDBNull(2) ? null : reader.GetString(2),
                    ChapterName = reader.GetString(3),
                    SubjectName = reader.GetString(4)
                });
            }
            return topics;
        }

        // Topic Methods
        public async Task<Topic?> GetTopicDetails(int topicId)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_topic_details(@topic_id)", conn);
            cmd.Parameters.AddWithValue("topic_id", topicId);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Topic
                {
                    TopicId = reader.GetInt32(0),
                    TopicName = reader.GetString(1),
                    Definition = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Explanation = reader.IsDBNull(3) ? null : reader.GetString(3),
                    ExtendedUnderstanding = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Keywords = reader.IsDBNull(5) ? null : (string[])reader[5],
                    DifficultyLevel = reader.IsDBNull(6) ? null : reader.GetString(6),
                    ChapterId = reader.GetInt32(7),
                    ChapterName = reader.GetString(8),
                    SubjectName = reader.GetString(9)
                };
            }
            return null;
        }

        // Flashcard Methods
        public async Task<List<Flashcard>> GetFlashcards(int topicId)
        {
            var flashcards = new List<Flashcard>();
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_flashcards(@topic_id)", conn);
            cmd.Parameters.AddWithValue("topic_id", topicId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                flashcards.Add(new Flashcard
                {
                    FlashcardId = reader.GetInt32(0),
                    Question = reader.GetString(1),
                    Answer = reader.GetString(2),
                    Hint = reader.IsDBNull(3) ? null : reader.GetString(3),
                    DifficultyLevel = reader.IsDBNull(4) ? null : reader.GetString(4)
                });
            }
            return flashcards;
        }

        // Quiz Methods
        public async Task<Quiz?> GetQuiz(int chapterId)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_quiz(@chapter_id)", conn);
            cmd.Parameters.AddWithValue("chapter_id", chapterId);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Quiz
                {
                    QuizId = reader.GetInt32(0),
                    QuizName = reader.GetString(1),
                    QuizType = reader.IsDBNull(2) ? null : reader.GetString(2),
                    DurationMinutes = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    TotalMarks = reader.IsDBNull(4) ? null : reader.GetInt32(4)
                };
            }
            return null;
        }

        public async Task<List<QuizQuestion>> GetQuizQuestions(int quizId)
        {
            var questions = new List<QuizQuestion>();
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_quiz_questions(@quiz_id)", conn);
            cmd.Parameters.AddWithValue("quiz_id", quizId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                questions.Add(new QuizQuestion
                {
                    QuestionId = reader.GetInt32(0),
                    QuestionText = reader.GetString(1),
                    QuestionType = reader.IsDBNull(2) ? null : reader.GetString(2),
                    OptionA = reader.IsDBNull(3) ? null : reader.GetString(3),
                    OptionB = reader.IsDBNull(4) ? null : reader.GetString(4),
                    OptionC = reader.IsDBNull(5) ? null : reader.GetString(5),
                    OptionD = reader.IsDBNull(6) ? null : reader.GetString(6),
                    CorrectAnswer = reader.GetString(7),
                    Marks = reader.GetInt32(8)
                });
            }
            return questions;
        }

        public async Task<int> SubmitQuiz(int userId, QuizSubmission submission)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT sp_submit_quiz(@user_id, @quiz_id, @score, @total_marks, @time_taken)", conn);
            cmd.Parameters.AddWithValue("user_id", userId);
            cmd.Parameters.AddWithValue("quiz_id", submission.QuizId);
            cmd.Parameters.AddWithValue("score", submission.Score);
            cmd.Parameters.AddWithValue("total_marks", submission.TotalMarks);
            cmd.Parameters.AddWithValue("time_taken", submission.TimeTaken);

            var result = await cmd.ExecuteScalarAsync();
            return result != null ? Convert.ToInt32(result) : 0;
        }

        // Forum Methods
        public async Task<List<ForumPost>> GetForumPosts(int topicId, int limit = 10)
        {
            var posts = new List<ForumPost>();
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_forum_posts(@topic_id, @limit)", conn);
            cmd.Parameters.AddWithValue("topic_id", topicId);
            cmd.Parameters.AddWithValue("limit", limit);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                posts.Add(new ForumPost
                {
                    PostId = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Content = reader.GetString(2),
                    UserName = reader.GetString(3),
                    LikesCount = reader.GetInt32(4),
                    CreatedAt = reader.GetDateTime(5)
                });
            }
            return posts;
        }

        // Syllabus Methods
        public async Task<List<Board>> GetBoards()
        {
            var boards = new List<Board>();
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_boards()", conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                boards.Add(new Board
                {
                    BoardId = reader.GetInt32(0),
                    BoardCode = reader.GetString(1),
                    BoardName = reader.GetString(2)
                });
            }
            return boards;
        }

        public async Task<List<Class>> GetClasses(int boardId)
        {
            var classes = new List<Class>();
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_classes(@board_id)", conn);
            cmd.Parameters.AddWithValue("board_id", boardId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                classes.Add(new Class
                {
                    ClassId = reader.GetInt32(0),
                    ClassNumber = reader.GetInt32(1),
                    ClassName = reader.GetString(2)
                });
            }
            return classes;
        }

        public async Task<List<Subject>> GetSubjects(int classId)
        {
            var subjects = new List<Subject>();
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_subjects(@class_id)", conn);
            cmd.Parameters.AddWithValue("class_id", classId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                subjects.Add(new Subject
                {
                    SubjectId = reader.GetInt32(0),
                    SubjectCode = reader.GetString(1),
                    SubjectName = reader.GetString(2)
                });
            }
            return subjects;
        }

        public async Task<List<Chapter>> GetChapters(int subjectId)
        {
            var chapters = new List<Chapter>();
            using var conn = GetConnection();
            await conn.OpenAsync();
            
            using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_chapters(@subject_id)", conn);
            cmd.Parameters.AddWithValue("subject_id", subjectId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                chapters.Add(new Chapter
                {
                    ChapterId = reader.GetInt32(0),
                    ChapterNumber = reader.GetInt32(1),
                    ChapterName = reader.GetString(2),
                    Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                    EstimatedHours = reader.IsDBNull(4) ? null : reader.GetDecimal(4)
                });
            }
            return chapters;
        }

        // Forgot Password Methods
        public async Task<User?> VerifyForgotPassword(string email, DateTime dob, string mobile)
        {
            _logger.LogInformation($"VerifyForgotPassword called for email: {email}");
            try
            {
                using var conn = GetConnection();
                await conn.OpenAsync();
                
                using var cmd = new NpgsqlCommand("SELECT * FROM sp_verify_forgot_password(@email, @dob, @mobile)", conn);
                cmd.Parameters.AddWithValue("email", email);
                cmd.Parameters.AddWithValue("dob", dob);
                cmd.Parameters.AddWithValue("mobile", mobile);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    _logger.LogInformation($"User verified for password reset: {email}");
                    return new User
                    {
                        UserId = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Email = reader.GetString(2)
                    };
                }
                _logger.LogWarning($"Verification failed for: {email}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"VerifyForgotPassword error: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> ResetPassword(int userId, string newPasswordHash)
        {
            _logger.LogInformation($"ResetPassword called for userId: {userId}");
            try
            {
                using var conn = GetConnection();
                await conn.OpenAsync();
                
                using var cmd = new NpgsqlCommand("SELECT sp_reset_password(@user_id, @new_password_hash)", conn);
                cmd.Parameters.AddWithValue("user_id", userId);
                cmd.Parameters.AddWithValue("new_password_hash", newPasswordHash);

                var result = await cmd.ExecuteScalarAsync();
                var success = result != null && (bool)result;
                _logger.LogInformation($"Password reset {(success ? "successful" : "failed")} for userId: {userId}");
                return success;
            }
            catch (Exception ex)
            {
                _logger.LogError($"ResetPassword error: {ex.Message}");
                throw;
            }
        }
    }
}
