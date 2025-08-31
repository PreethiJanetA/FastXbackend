using FastxWebApi.Interfaces;
using FastxWebApi.Models.DTOs;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FastxWebApi.Services
{
    public class TokenService : ITokenService
    {
        private readonly SymmetricSecurityKey _key;

        public TokenService(IConfiguration configuration)
        {

            string secret = configuration["Tokens:JWT"];

            // Check for null or whitespace first.
            if (string.IsNullOrWhiteSpace(secret))
            {
                throw new ArgumentException("JWT secret key is missing in configuration.");
            }

            // Only create the key if the secret is valid.
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        }
        public async Task<string> GenerateToken(TokenUser user)
        {
            //Payload
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,user.Username),
                new Claim(ClaimTypes.Role,user.Role),

            };
            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256Signature);
            //loading the token details
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(2),
                SigningCredentials = creds,


            };
            var tokenHandler = new JwtSecurityTokenHandler();
            //generating the token
            var token = tokenHandler.CreateToken(descriptor);
            return tokenHandler.WriteToken(token);
        }

    }
}
