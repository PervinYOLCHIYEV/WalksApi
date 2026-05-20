using Microsoft.AspNetCore.Identity;

namespace TestWalks.Repositories
{
    //public interface ITokenRepository
    //{
    //    string CreateJWTToken(IdentityUser user , List<string> roles );
    //}
    public interface ITokenRepository
    {
        string CreateJWTToken(IdentityUser user, List<string> roles);
    }
}
