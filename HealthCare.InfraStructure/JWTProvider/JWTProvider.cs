using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HealthCare.Application.Abstraction.IJWTProvider;
using HealthCare.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HealthCare.InfraStructure.JWTProvider
{
    public class JWTProvider(IConfiguration configuration) : IJWTProvider
    {
        public string GenerateAuthToken(User user)
        {
            var descriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(UserClaims.UserId,user.Id.ToString()),
                    new Claim(ClaimTypes.Role,user.UserRole.ToString()),
                   new Claim(Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Email,user.Email)

                }),
                Audience = configuration["JWT:Audience"],
                Issuer = configuration["JWT:Issuer"],
                Expires = DateTime.UtcNow.AddMinutes(15),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes
               (configuration["JWT:Key"]!)), SecurityAlgorithms.HmacSha384)
            };
            var tokenhandler = new JwtSecurityTokenHandler();
            var tokendescriptor = tokenhandler.CreateToken(descriptor);
            var token = tokenhandler.WriteToken(tokendescriptor);
            return token;

        }
    }
    }

