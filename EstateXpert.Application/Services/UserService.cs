using EstateXpert.Application.DTOs;
using EstateXpert.Application.Interface.IRepositories;
using EstateXpert.Application.Interface.IServices;
using EstateXpert.Domain.Entities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EstateXpert.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public UserService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<User?> AuthenticateAsync(LoginDto loginDto)
        {
            var passwordHash = HashPassword(loginDto.Password);
            var user = await _userRepository.AuthenticateAsync(loginDto.Email, passwordHash);

            if (user != null)
            {
                // Reset failed login attempts on successful login
                await _userRepository.UpdateLoginAttemptsAsync(loginDto.Email, true);
            }
            else
            {
                // Increment failed attempts
                await _userRepository.UpdateLoginAttemptsAsync(loginDto.Email, false);
            }

            return user;
        }

        public async Task<bool> RegisterAsync(RegisterDto registerDto)
        {
            // Validate input
            if (registerDto.Password != registerDto.ConfirmPassword)
                throw new ArgumentException("Passwords do not match");

            if (await _userRepository.EmailExistsAsync(registerDto.Email))
                throw new ArgumentException("Email already exists");

            if (await _userRepository.PhoneExistsAsync(registerDto.Phone))
                throw new ArgumentException("Phone number already exists");

            // Validate password strength
            if (!IsPasswordStrong(registerDto.Password))
                throw new ArgumentException("Password does not meet security requirements");

            var user = new User
            {
                Email = registerDto.Email,
                PasswordHash = HashPassword(registerDto.Password),
                FullName = registerDto.FullName,
                Phone = registerDto.Phone,
                Role = registerDto.Role,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var userId = await _userRepository.AddAsync(user);
            return userId > 0;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password + _configuration["HashSalt"]);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private bool IsPasswordStrong(string password)
        {
            // Minimum 8 chars, 1 uppercase, 1 digit, 1 special char
            return password.Length >= 8 &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsDigit) &&
                   password.Any(ch => !char.IsLetterOrDigit(ch));
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }
    }
}
