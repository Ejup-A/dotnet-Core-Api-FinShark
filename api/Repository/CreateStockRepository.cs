using System.Data.SqlClient;
using api.Interfaces;
using api.models;
using api.Data;
using api.Controllers;
using api.Update.Dtos.Stock;
using api.Helpers;

namespace api.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly DatabaseHelper _dbHelper;

        public StockRepository(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<List<Stock>> GetAllAsync(QueryObject query)
        {
            var stocks = new List<Stock>();
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var baseQuery = "SELECT * FROM Stocks WHERE 1=1";
            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(query.CompanyName))
            {
                baseQuery += " AND CompanyName LIKE @CompanyName";
                parameters.Add(new SqlParameter("@CompanyName", "%" + query.CompanyName + "%"));
            }

            if (!string.IsNullOrWhiteSpace(query.Symbol))
            {
                baseQuery += " AND Symbol LIKE @Symbol";
                parameters.Add(new SqlParameter("@Symbol", "%" + query.Symbol + "%"));
            }

            if (!string.IsNullOrWhiteSpace(query.SortBy) && query.SortBy.Equals("Symbol", StringComparison.OrdinalIgnoreCase))
            {
                baseQuery += query.IsDescending ? " ORDER BY Symbol DESC" : " ORDER BY Symbol ASC";
            }

            baseQuery += " OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
            parameters.Add(new SqlParameter("@Offset", (query.PageNumber - 1) * query.PageSize));
            parameters.Add(new SqlParameter("@PageSize", query.PageSize));

            using var command = new SqlCommand(baseQuery, connection);
            command.Parameters.AddRange(parameters.ToArray());
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                stocks.Add(new Stock
                {
                    Id = (int)reader["Id"],
                    Symbol = reader["Symbol"].ToString(),
                    CompanyName = reader["CompanyName"].ToString(),
                    Purchase = (decimal)reader["Purchase"],
                    LastDiv = (decimal)reader["LastDiv"],
                    Industry = reader["Industry"].ToString(),
                    MarketCap = (long)reader["MarketCap"]
                });
            }

            // For comments, we can load them separately if needed, but for simplicity, skip includes for now
            return stocks;
        }

        public async Task<Stock?> GetByIdAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = "SELECT * FROM Stocks WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Stock
                {
                    Id = (int)reader["Id"],
                    Symbol = reader["Symbol"].ToString(),
                    CompanyName = reader["CompanyName"].ToString(),
                    Purchase = (decimal)reader["Purchase"],
                    LastDiv = (decimal)reader["LastDiv"],
                    Industry = reader["Industry"].ToString(),
                    MarketCap = (long)reader["MarketCap"]
                };
            }
            return null;
        }

        public async Task<Stock> CreateAsync(Stock stockModel)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = @"INSERT INTO Stocks (Symbol, CompanyName, Purchase, LastDiv, Industry, MarketCap)
                          VALUES (@Symbol, @CompanyName, @Purchase, @LastDiv, @Industry, @MarketCap);
                          SELECT SCOPE_IDENTITY();";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Symbol", stockModel.Symbol);
            command.Parameters.AddWithValue("@CompanyName", stockModel.CompanyName);
            command.Parameters.AddWithValue("@Purchase", stockModel.Purchase);
            command.Parameters.AddWithValue("@LastDiv", stockModel.LastDiv);
            command.Parameters.AddWithValue("@Industry", stockModel.Industry);
            command.Parameters.AddWithValue("@MarketCap", stockModel.MarketCap);
            stockModel.Id = Convert.ToInt32(await command.ExecuteScalarAsync());
            return stockModel;
        }

        public async Task<Stock?> DeleteAsync(int id)
        {
            var stock = await GetByIdAsync(id);
            if (stock == null) return null;

            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = "DELETE FROM Stocks WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            await command.ExecuteNonQueryAsync();
            return stock;
        }

        public async Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto stockDto)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = @"UPDATE Stocks SET Symbol = @Symbol, CompanyName = @CompanyName, Purchase = @Purchase,
                          LastDiv = @LastDiv, Industry = @Industry, MarketCap = @MarketCap WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@Symbol", stockDto.Symbol);
            command.Parameters.AddWithValue("@CompanyName", stockDto.CompanyName);
            command.Parameters.AddWithValue("@Purchase", stockDto.Purchase);
            command.Parameters.AddWithValue("@LastDiv", stockDto.LastDiv);
            command.Parameters.AddWithValue("@Industry", stockDto.Industry);
            command.Parameters.AddWithValue("@MarketCap", stockDto.MarketCap);
            var result = await command.ExecuteNonQueryAsync();
            if (result > 0)
            {
                return await GetByIdAsync(id);
            }
            return null;
        }

        public async Task<bool> StockExist(int id)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = "SELECT COUNT(1) FROM Stocks WHERE Id = @Id";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            var count = (int)await command.ExecuteScalarAsync();
            return count > 0;
        }

        public async Task<Stock?> GetBySymbolAsync(string symbol)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = "SELECT * FROM Stocks WHERE Symbol = @Symbol";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Symbol", symbol);
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Stock
                {
                    Id = (int)reader["Id"],
                    Symbol = reader["Symbol"].ToString(),
                    CompanyName = reader["CompanyName"].ToString(),
                    Purchase = (decimal)reader["Purchase"],
                    LastDiv = (decimal)reader["LastDiv"],
                    Industry = reader["Industry"].ToString(),
                    MarketCap = (long)reader["MarketCap"]
                };
            }
            return null;
        }
    }
}