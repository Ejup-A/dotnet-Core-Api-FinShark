using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using api.Data;
using api.models;
using api.User.models;

namespace api.Repository
{
    public class UserRepository
    {
        private readonly DatabaseHelper _dbHelper;

        public UserRepository(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<AppUser?> GetUserByUsernameAsync(string username)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = "SELECT * FROM AspNetUsers WHERE UserName = @UserName";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", username);
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new AppUser
                {
                    Id = reader["Id"].ToString(),
                    UserName = reader["UserName"].ToString(),
                    Email = reader["Email"].ToString(),
                    PasswordHash = reader["PasswordHash"].ToString()
                };
            }
            return null;
        }

        public async Task<bool> CreateUserAsync(AppUser user, string password)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = @"INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount)
                          VALUES (@Id, @UserName, @NormalizedUserName, @Email, @NormalizedEmail, @EmailConfirmed, @PasswordHash, @SecurityStamp, @ConcurrencyStamp, @PhoneNumber, @PhoneNumberConfirmed, @TwoFactorEnabled, @LockoutEnd, @LockoutEnabled, @AccessFailedCount)";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", user.Id);
            command.Parameters.AddWithValue("@UserName", user.UserName);
            command.Parameters.AddWithValue("@NormalizedUserName", user.UserName.ToUpper());
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@NormalizedEmail", user.Email.ToUpper());
            command.Parameters.AddWithValue("@EmailConfirmed", true);
            command.Parameters.AddWithValue("@PasswordHash", HashPassword(password));
            command.Parameters.AddWithValue("@SecurityStamp", Guid.NewGuid().ToString());
            command.Parameters.AddWithValue("@ConcurrencyStamp", Guid.NewGuid().ToString());
            command.Parameters.AddWithValue("@PhoneNumber", DBNull.Value);
            command.Parameters.AddWithValue("@PhoneNumberConfirmed", false);
            command.Parameters.AddWithValue("@TwoFactorEnabled", false);
            command.Parameters.AddWithValue("@LockoutEnd", DBNull.Value);
            command.Parameters.AddWithValue("@LockoutEnabled", true);
            command.Parameters.AddWithValue("@AccessFailedCount", 0);
            var result = await command.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<bool> CheckPasswordAsync(AppUser user, string password)
        {
            return VerifyPassword(password, user.PasswordHash);
        }

        private string HashPassword(string password)
        {
            // Simple hash for demo, in real app use proper hashing like BCrypt
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }
    }
}