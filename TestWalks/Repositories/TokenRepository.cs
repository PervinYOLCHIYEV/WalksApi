using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace TestWalks.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly IConfiguration configuration;

        public TokenRepository(IConfiguration configuration)   //why ?
        {
            this.configuration = configuration;        
        }

        

        public string CreateJWTToken(IdentityUser user, List<string> roles)
        {
            //Create Claims 
            var claims = new List<Claim>();   //A claim is a piece of information about the user that is stored inside the JWT.
                                              //Examples: Email, Role, Name, UserId, etc.
                                              //Claims are used later in authorization to check if the user has the right permissions.
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

            foreach (var role in roles)   //WHY LIKE THIS ONE ?  and what is this one is doing there ?
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
             var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"])); 
             var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"], // we can do without the issuer :
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }



    }

}
