using System;
using api.User.models;

namespace api.Token.Interfaces
{
    public interface ITokenService
    {
         string CreateToken(AppUser user);
    }
}