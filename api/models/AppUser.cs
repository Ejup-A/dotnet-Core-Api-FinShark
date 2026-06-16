using Microsoft.AspNetCore.Identity;
using api.Portfolios.models;
using api.models;

namespace api.User.models
{
    public class AppUser : IdentityUser
    {
        public List<Portfolio> Portfolios { get; set; } = new List<Portfolio>();

    }
}