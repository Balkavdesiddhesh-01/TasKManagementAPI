using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System.CodeDom.Compiler;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TasKManagementAPI.Data;
using TasKManagementAPI.DTOs;
using TasKManagementAPI.Models;

namespace TasKManagementAPI.Services
{
    public class AuthService : IAuthService
    {

        private readonly ApplicationDbContext _Context;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _Context = context;
            _configuration = configuration;
        }


        public async Task<UserReasponseDto> RegisterAsync(RegisterDto registerDto)
        {
            // check if user already exists
            var existingUser = await _Context.Users
                .FirstOrDefaultAsync(u => u.Email == registerDto.Email ||
                                     u.Username == registerDto.UserName);

            if(existingUser != null)
            {
                throw new InvalidOperationException(
                    "User with this email or username already exist");
            }

            // hash the password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.password);

            // create new user
            var user = new User
            {
                Username = registerDto.UserName,
                Email = registerDto.Email,
                PasswordHadh = passwordHash,
                CreatedAt = DateTime.UtcNow
            };

            //add to database
            _Context.Users.Add(user);  // in memory insertion

            await _Context.SaveChangesAsync();  // persist to database

            return new UserReasponseDto
            {
                Id = user.id,
                UserName = user.Username,
                Email = user.Email,
                CraetedDate = user.CreatedAt
            };
        }

        public async Task<LoginReasponseDto> LoginAsync(LoginDto loginDto)
        {
            //find user by email
            var user = await _Context.Users
                .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            //check if user exists
            if(user == null)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }


            //verify password 
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.password, user.PasswordHadh);

            if(!isPasswordValid)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }


            //generate JWT Token 
            var token = GenerateJwtToken(user);
            var expiresAt = DateTime.UtcNow.AddMinutes(double.Parse(_configuration["JwtSettings:ExpiryMinutes"]!));


            return new LoginReasponseDto
            {
                Token = token,
                User = new UserReasponseDto
                {
                    Id = user.id,
                    UserName = user.Username,
                    Email = user.Email,
                    CraetedDate = user.CreatedAt,
                },

                ExpireAt = expiresAt
            };

        }


        private string GenerateJwtToken(User user)
        {
            //get JWT settings from Configuration
            var secretKey = _configuration["JwtSettings:SecretKey"];
            var issuer = _configuration["JwtSettings:Issuer"];
            var audience = _configuration["JwtSettings:Audience"];
            var expiryMinutes = double.Parse(_configuration["JwtSettings:ExpiryMinutes"]!);

            // create sucurity key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //define claims (user information to include in token)
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())

            };

            //create token
            var token = new JwtSecurityToken(
               issuer : issuer,
               audience : audience,
               claims : claims,
               expires : DateTime.UtcNow.AddMinutes(expiryMinutes),
               signingCredentials : credentials

                );


            //return token  as string
            return new JwtSecurityTokenHandler().WriteToken(token);


        }



    }
}
