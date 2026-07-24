using System;
using System.Collections.Generic;
using System.Text;
using BCrypt.Net;
using HealthCare.Application.Abstraction.AppEncryption;

namespace HealthCare.InfraStructure.AppEncryption
{
    public class AppEncryption : IAppEncryption
    {
        public string GenerateSalt()
        {
           return BCrypt.Net.BCrypt.GenerateSalt();
        }

        public string HashPassword(string password, string salt)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, salt);
        }
    }
}
