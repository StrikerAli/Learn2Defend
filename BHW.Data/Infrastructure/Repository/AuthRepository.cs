using BHW.Common.DTO.AuthDTO;
using BHW.Common.ResponseModel;
using BHW.Data.Context;
using BHW.Data.Infrastructure.Entities;
using BHW.Data.Infrastructure.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace BHW.Data.Infrastructure.Repository
{
    public class AuthRepository : GenericRepository<SystemUsers>, IAuthRepository
    {
        public AuthRepository(ApplicationDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : base(context, configuration, httpContextAccessor)
        {
        }

        private ApplicationDbContext _appContext => (ApplicationDbContext)_context;

        private IConfiguration configuration => (IConfiguration)_configuration;
        private IHttpContextAccessor httpContextAccessor => (IHttpContextAccessor)_httpContextAccessor;

        public async Task<ServiceResponse<bool>> ChangePassword(int userId, string newPassword)
        {
            var user = await _appContext.SystemUsers.FindAsync(userId);
            if (user == null)
            {
                return new ServiceResponse<bool>
                {
                    Success = false,
                    Message = "User not found."
                };
            }

            CreatePasswordHash(newPassword, out byte[] passwordHash, out byte[] passwordSalt);

            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            await _appContext.SaveChangesAsync();

            return new ServiceResponse<bool> { Data = true, Message = "Password has been changed." };
        }

        public async Task<ServiceResponse<string>> Login(LoginDTO req)
        {
            var response = new ServiceResponse<string>();
            var user = await _appContext.SystemUsers
                .FirstOrDefaultAsync(x => x.Email.ToLower().Equals(req.UserEmail.ToLower()) && !x.IsDeleted && x.IsActive);
            if (user == null)
            {
                response.Success = false;
                response.Message = "User not found.";
            }
            else if (!VerifyPasswordHash(req.Password, user.PasswordHash, user.PasswordSalt))
            {
                response.Success = false;
                response.Message = "Wrong password.";
            }
            else
            {
                response.Data = CreateToken(user);
            }
            return response;
        }

        public async Task<ServiceResponse<int>> Register(SystemUsers user, string password)
        {
            if (await UserExists(user.UserName, user.Email))
            {
                return new ServiceResponse<int>
                {
                    Success = false,
                    Message = "User already exists."
                };
            }

            CreatePasswordHash(password, out byte[] passwordHash, out byte[] passwordSalt);

            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            _appContext.SystemUsers.Add(user);
            await _appContext.SaveChangesAsync();

            return new ServiceResponse<int> { Data = (int)user.Id, Message = "Registration successful!" };
        }
        public async Task<ServiceResponse<SystemUsers>> AddSystemUser(RegisterDTO request)
        {
            if (await UserExists(request.UserName, request.Email))
            {
                return new ServiceResponse<SystemUsers>
                {
                    Success = false,
                    Message = "User already exists."
                };
            }

            CreatePasswordHash(request.Password, out byte[] passwordHash, out byte[] passwordSalt);

            SystemUsers systemUsers =  new SystemUsers();

            systemUsers.FullName = request.FullName ?? systemUsers.FullName;
            systemUsers.Phone = request.Phone ?? systemUsers.Phone;
            systemUsers.Email = request.Email ?? systemUsers.Email;
            systemUsers.UserName = !request.UserName.IsNullOrEmpty() ? request.UserName : systemUsers.UserName;
            systemUsers.PasswordHash = passwordHash;
            systemUsers.PasswordSalt = passwordSalt;
            systemUsers.RoleId = request.RoleId;

            _appContext.SystemUsers.Add(systemUsers);
            await _appContext.SaveChangesAsync();

            return new ServiceResponse<SystemUsers> { Data = systemUsers, Message = "Registration successful!" };
        }
        public async Task<bool> UserExists(string userName, string userEmail)
        {
            if (await _appContext.SystemUsers.AnyAsync(user => user.UserName.ToLower()
                 .Equals(userName.ToLower()) || user.Email.ToLower().Equals(userEmail.ToLower())  ))
            {
                return true;
            }
            return false;
        }
        // Create Password Hash
        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac
                    .ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }
        // Verify Password Hash
        private bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512(passwordSalt))
            {
                var computedHash =
                    hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return computedHash.SequenceEqual(passwordHash);
            }
        }

        // Create Token
        private string CreateToken(SystemUsers user)
        {
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.RoleId.ToString())
            };
            
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetSection("JWT:Secret").Value ?? "JWTAuthenticationHIGHsecuredPasswordVVVp1OH7Xzyr"));

            var token = new JwtSecurityToken(
                issuer: configuration["JWT:ValidIssuer"],
                audience: configuration["JWT:ValidAudience"],
                expires: DateTime.Now.AddDays(1),
                notBefore: DateTime.Now,
                claims: claims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                );
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return jwt;
        }

        public async Task<SystemUsers> GetUserByEmail(string email)
        {
            return await _appContext.SystemUsers.FirstOrDefaultAsync(u => u.Email.Equals(email))?? new SystemUsers();
        }

        public async Task<bool> UserExists(string userEmail)
        {
            return await _appContext.SystemUsers
                .AnyAsync(user => user.Email.ToLower().Equals(userEmail.ToLower()));
        }

    }
}
