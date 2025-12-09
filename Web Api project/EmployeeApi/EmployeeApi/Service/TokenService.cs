using EmployeeApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


//using System.Text.Encodings;

namespace EmployeeApi.Service
{
    public class TokenService : ITokenService
    {
     
        private readonly IConfiguration config;

        public TokenService (IConfiguration configuration)
        {
            config = configuration;
        }

        public string generateAccessToken(User user)
        {
            var claims = new[] 
            {
                new Claim (ClaimTypes.Name ,user.username),
                new Claim (ClaimTypes.Role ,user.role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["JWT:Key"]));


            var token = new JwtSecurityToken
            (
                issuer: config["JWT:Issuer"],
                audience: config["JWT:Audience"],
                claims:claims,
                expires:DateTime.UtcNow.AddMinutes(2),
                signingCredentials :new SigningCredentials(key,SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
           
        }




        (string Token, DateTime Expires) ITokenService.GenerateRefreshToken()

        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return (
                Token: Convert.ToBase64String (randomNumber),
                Expires: DateTime.UtcNow.AddDays(7)
            );
        }

        // end of class
    }
}
