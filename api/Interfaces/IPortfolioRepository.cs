using api.models;
using api.User.models;
using System.Collections.Generic;
using api.Portfolios.models;

namespace api.Interfaces
{
    public interface IPortfolioRepository
    {
        Task<List<Stock>> GetUserPortfolio(AppUser user);

        Task<Portfolio?> CreateAsync(Portfolio portfolio);

        Task<Portfolio?> DeletePortfolio(AppUser appUser, string symbol);
    }
}