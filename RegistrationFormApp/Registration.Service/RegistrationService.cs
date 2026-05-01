using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Registration.DAL;
using Registration.Model;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;



namespace Registration.Service
    {
        public class RegistrationService
        {
            public readonly RegistrationContext _context;

            public RegistrationService(RegistrationContext context)
            {
                _context = context;
            }

           
            public UserModel GetUserById(int userId)
            {
                return _context.Users.FirstOrDefault(u => u.Id == userId);
            }

            public void AddUser(UserModel user)
            {
                user.CreatedAt = DateTime.Now;
                user.IsActive = true;

                _context.Users.Add(user);
                _context.SaveChanges();
            }

        
            public void AddLogin(LoginModel login)
            {
                var user = GetUserById(login.UserId);

                if (user == null)
                {
                    throw new Exception("Invalid UserId");
                }

                login.LastLogin = DateTime.Now;

                _context.Login.Add(login);
                _context.SaveChanges();
            }

            
            public LoginModel ValidateLogin(string email, string passwordHash)
            {
                return _context.Login
                    .FirstOrDefault(l => l.Email == email && l.PasswordHash == passwordHash);
            }

        public List<UserModel> GetAllUsers()
        {
            return _context.Users.ToList();
        }

        public void UpdateUser(UserModel user)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Id == user.Id);

            if (existingUser == null)
            {
                throw new Exception("User not found");
            }

            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Role = user.Role;
            existingUser.PhoneNumber = user.PhoneNumber;

            _context.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                throw new Exception("User not found");
            }

            _context.Users.Remove(user);
            _context.SaveChanges();
        }

        public string GenerateJwtToken(LoginModel user, IConfiguration config)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(ClaimTypes.Name, user.Email),
        new Claim("UserId", user.UserId.ToString())
    };

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
    }

