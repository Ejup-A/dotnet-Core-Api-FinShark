using System.Data.SqlClient;
using api.Interfaces;
using api.models;
using api.Data;
using api.Update.Dtos.Comment;
using api.Comment.Helpers;
using api.User.models;
using CommentModel = api.models.Comment;

namespace api.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly DatabaseHelper _dbHelper;

        public CommentRepository(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<List<CommentModel>> GetAllAsync(CommentQueryObject queryObject)
        {
            var comments = new List<CommentModel>();
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = @"SELECT c.*, u.UserName, u.Email FROM Comments c
                          INNER JOIN AspNetUsers u ON c.AppUserId = u.Id";
            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(queryObject.Symbol))
            {
                query += " INNER JOIN Stocks s ON c.StockId = s.Id WHERE s.Symbol = @Symbol";
                parameters.Add(new SqlParameter("@Symbol", queryObject.Symbol));
            }
            else
            {
                query += " WHERE 1=1";
            }

            if (queryObject.IsDescending)
            {
                query += " ORDER BY c.CreatedOn DESC";
            }

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parameters.ToArray());
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                comments.Add(new CommentModel
                {
                    Id = (int)reader["Id"],
                    Title = reader["Title"].ToString(),
                    Content = reader["Content"].ToString(),
                    CreatedOn = (DateTime)reader["CreatedOn"],
                    StockId = reader["StockId"] as int?,
                    AppUserId = reader["AppUserId"].ToString(),
                    AppUser = new AppUser { UserName = reader["UserName"].ToString(), Email = reader["Email"].ToString() }
                });
            }
            return comments;
        }

        public async Task<CommentModel?> GetByIdAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = @"SELECT c.*, u.UserName, u.Email FROM Comments c
                          INNER JOIN AspNetUsers u ON c.AppUserId = u.Id
                          WHERE c.Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new CommentModel
                {
                    Id = (int)reader["Id"],
                    Title = reader["Title"].ToString(),
                    Content = reader["Content"].ToString(),
                    CreatedOn = (DateTime)reader["CreatedOn"],
                    StockId = reader["StockId"] as int?,
                    AppUserId = reader["AppUserId"].ToString(),
                    AppUser = new AppUser { UserName = reader["UserName"].ToString(), Email = reader["Email"].ToString() }
                };
            }
            return null;
        }

        public async Task<CommentModel> CreateAsync(CommentModel commentModel)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = @"INSERT INTO Comments (Title, Content, CreatedOn, StockId, AppUserId)
                          VALUES (@Title, @Content, @CreatedOn, @StockId, @AppUserId);
                          SELECT SCOPE_IDENTITY();";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Title", commentModel.Title);
            command.Parameters.AddWithValue("@Content", commentModel.Content);
            command.Parameters.AddWithValue("@CreatedOn", commentModel.CreatedOn);
            command.Parameters.AddWithValue("@StockId", commentModel.StockId ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@AppUserId", commentModel.AppUserId);
            commentModel.Id = Convert.ToInt32(await command.ExecuteScalarAsync());
            return commentModel;
        }

        public async Task<CommentModel?> UpdateAsync(UpdateCommentRequest commentRequest, int id)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = "UPDATE Comments SET Title = @Title, Content = @Content WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@Title", commentRequest.Title);
            command.Parameters.AddWithValue("@Content", commentRequest.Content);
            var result = await command.ExecuteNonQueryAsync();
            if (result > 0)
            {
                return await GetByIdAsync(id);
            }
            return null;
        }

        public async Task<CommentModel?> DeleteAsync(int id)
        {
            var comment = await GetByIdAsync(id);
            if (comment == null) return null;

            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = "DELETE FROM Comments WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
            return comment;
        }
    }
}