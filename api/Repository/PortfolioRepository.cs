using System.Data.SqlClient;
using api.Interfaces;
using api.models;
using api.User.models;
using api.Data;
using api.Portfolios.models;

namespace api.Repository
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly DatabaseHelper _dbHelper;

        public PortfolioRepository(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<List<Stock>> GetUserPortfolio(AppUser user)
        {
            var stocks = new List<Stock>();
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = @"SELECT s.Id, s.Symbol, s.CompanyName, s.Purchase, s.LastDiv, s.Industry, s.MarketCap
                          FROM Portfolios p
                          INNER JOIN Stocks s ON p.StockId = s.Id
                          WHERE p.AppUserId = @AppUserId";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AppUserId", user.Id);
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
            return stocks;
        }

        public async Task<Portfolio?> CreateAsync(Portfolio portfolio)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = "INSERT INTO Portfolios (AppUserId, StockId) VALUES (@AppUserId, @StockId)";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AppUserId", portfolio.AppUserId);
            command.Parameters.AddWithValue("@StockId", portfolio.StockId);
            await command.ExecuteNonQueryAsync();
            return portfolio;
        }

        public async Task<Portfolio?> DeletePortfolio(AppUser appUser, string symbol)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            var query = @"DELETE FROM Portfolios
                          WHERE AppUserId = @AppUserId AND StockId = (SELECT Id FROM Stocks WHERE Symbol = @Symbol)";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AppUserId", appUser.Id);
            command.Parameters.AddWithValue("@Symbol", symbol);
            var result = await command.ExecuteNonQueryAsync();
            if (result > 0)
            {
                return new Portfolio { AppUserId = appUser.Id, StockId = 0 }; // Dummy, since we don't have StockId here
            }
            return null;
        }
    }
}