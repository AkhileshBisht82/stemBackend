using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Enums;
using STEMApp.Core.Interfaces;

namespace STEMApp.Application.Services
{
    public class AuthService : IAuthService
    {
        private static readonly TimeSpan VerificationCodeLifetime = TimeSpan.FromMinutes(10);
        private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(60);
        private const int MaximumVerificationAttempts = 5;

        private readonly IUnitOfWork _uow;
        private readonly IConfiguration _config;
        private readonly IEmailSender _emailSender;

        public AuthService(IUnitOfWork uow, IConfiguration config, IEmailSender emailSender)
        {
            _uow = uow;
            _config = config;
            _emailSender = emailSender;
        }

        public async Task<RegistrationResponse> RegisterAsync(RegisterRequest request)
        {
            if (request.Role != UserRole.Student
                && request.Role != UserRole.Parent
                && request.Role != UserRole.Teacher)
            {
                throw new InvalidOperationException("Admin accounts must be provisioned outside public registration.");
            }

            if (request.Role == UserRole.Student
                && !request.SchoolId.HasValue
                && (string.IsNullOrWhiteSpace(request.SchoolName) || string.IsNullOrWhiteSpace(request.SchoolAddress)))
                throw new InvalidOperationException("School name and school address are required for student registration.");

            var existing = await _uow.Users.FindAsync(u => u.Email.ToLower() == request.Email.ToLower());
            if (existing.Count > 0)
                throw new InvalidOperationException("Email already registered.");

            Guid? parentId = null;
            if (request.Role == UserRole.Student && request.ParentId.HasValue)
            {
                var parent = await _uow.Users.GetByIdAsync(request.ParentId.Value);
                if (parent == null || parent.Role != UserRole.Parent)
                    throw new InvalidOperationException("Invalid parent specified.");

                parentId = parent.Id;
            }

            Guid? teacherId = null;
            if (request.Role == UserRole.Student && request.TeacherId.HasValue)
            {
                var teacher = await _uow.Users.GetByIdAsync(request.TeacherId.Value);
                if (teacher == null || teacher.Role != UserRole.Teacher)
                    throw new InvalidOperationException("Invalid teacher specified.");

                teacherId = teacher.Id;
            }

            School? school = null;
            if (request.SchoolId.HasValue)
            {
                school = await _uow.Schools.GetByIdAsync(request.SchoolId.Value)
                    ?? throw new InvalidOperationException("The specified school does not exist.");
            }

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email.Trim().ToLowerInvariant(),
                PhoneNumber = request.PhoneNumber,
                SchoolId = school?.Id,
                SchoolName = school != null ? school.Name : (string.IsNullOrWhiteSpace(request.SchoolName) ? null : request.SchoolName.Trim()),
                SchoolAddress = school != null ? school.Address : (string.IsNullOrWhiteSpace(request.SchoolAddress) ? null : request.SchoolAddress.Trim()),
                PasswordHash = UserPasswordHasher.Hash(request.Password),
                Role = request.Role,
                Age = request.Age,
                ParentId = parentId,
                TeacherId = teacherId,
                ParentalConsentGiven = request.Role != UserRole.Student
            };

            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();
            await SendVerificationCodeAsync(user);

            return new RegistrationResponse
            {
                UserId = user.Id,
                Email = user.Email,
                IsEmailVerified = false,
                Message = "Registration successful. Verify your email with the code we sent before logging in."
            };
        }

        public async Task<AuthResponse> VerifyEmailAsync(VerifyEmailRequest request)
        {
            var user = await FindUserByEmailAsync(request.Email);
            if (user == null || user.IsEmailVerified)
                throw new InvalidOperationException("The verification code is invalid or expired.");

            if (user.EmailVerificationAttempts >= MaximumVerificationAttempts)
                throw new InvalidOperationException("Too many verification attempts. Request a new code.");

            if (!user.EmailVerificationExpiresAt.HasValue
                || user.EmailVerificationExpiresAt.Value <= DateTime.UtcNow
                || string.IsNullOrEmpty(user.EmailVerificationCodeHash))
                throw new InvalidOperationException("The verification code is invalid or expired.");

            user.EmailVerificationAttempts++;
            if (!VerifyVerificationCode(request.Code, user.EmailVerificationCodeHash))
            {
                await _uow.Users.UpdateAsync(user);
                await _uow.SaveChangesAsync();
                throw new InvalidOperationException("The verification code is invalid or expired.");
            }

            user.IsEmailVerified = true;
            user.EmailVerificationCodeHash = null;
            user.EmailVerificationExpiresAt = null;
            user.EmailVerificationLastSentAt = null;
            user.EmailVerificationAttempts = 0;
            await _uow.Users.UpdateAsync(user);
            await _uow.SaveChangesAsync();

            return GenerateAuthResponse(user);
        }

        public async Task SendVerificationCodeToUserAsync(Guid userId)
        {
            var user = await _uow.Users.GetByIdAsync(userId)
                ?? throw new InvalidOperationException("User not found.");
            await SendVerificationCodeAsync(user);
        }

        public async Task ResendVerificationCodeAsync(ResendVerificationRequest request)
        {
            var user = await FindUserByEmailAsync(request.Email);
            if (user == null || user.IsEmailVerified)
                return;

            if (user.EmailVerificationLastSentAt.HasValue
                && DateTime.UtcNow - user.EmailVerificationLastSentAt.Value < ResendCooldown)
                throw new InvalidOperationException("Please wait before requesting another verification code.");

            await SendVerificationCodeAsync(user);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();
            var users = await _uow.Users.FindAsync(u => u.Email == normalizedEmail);
            var user = users.FirstOrDefault();
            if (user == null || !UserPasswordHasher.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid email or password.");
            if (UserPasswordHasher.NeedsUpgrade(user.PasswordHash))
            {
                user.PasswordHash = UserPasswordHasher.Hash(request.Password);
                await _uow.Users.UpdateAsync(user);
                await _uow.SaveChangesAsync();
            }
            if (!user.IsEmailVerified)
                throw new UnauthorizedAccessException("Verify your email before logging in.");

            return GenerateAuthResponse(user);
        }

        public async Task<UserDto> GetCurrentUserAsync(Guid userId)
        {
            var user = await _uow.Users.GetByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");

            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                SchoolName = user.SchoolName,
                SchoolAddress = user.SchoolAddress,
                Role = user.Role,
                Age = user.Age,
                AvatarUrl = user.AvatarUrl,
                IsEmailVerified = user.IsEmailVerified,
                ParentalConsentGiven = user.ParentalConsentGiven,
                TeacherId = user.TeacherId,
                CreatedAt = user.CreatedAt,
                SchoolId = user.SchoolId
            };
        }

        private async Task<User?> FindUserByEmailAsync(string email)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            var users = await _uow.Users.FindAsync(user => user.Email == normalizedEmail);
            return users.FirstOrDefault();
        }

        private async Task SendVerificationCodeAsync(User user)
        {
            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            var now = DateTime.UtcNow;
            user.EmailVerificationCodeHash = HashVerificationCode(code);
            user.EmailVerificationExpiresAt = now.Add(VerificationCodeLifetime);
            user.EmailVerificationLastSentAt = now;
            user.EmailVerificationAttempts = 0;
            await _uow.Users.UpdateAsync(user);
            await _uow.SaveChangesAsync();
            await _emailSender.SendVerificationCodeAsync(
                user.Email,
                user.FullName,
                code,
                user.EmailVerificationExpiresAt.Value);
        }

        private string HashVerificationCode(string code)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT signing key must be configured to protect verification codes."));
            using var hmac = new HMACSHA256(key);
            return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(code)));
        }

        private bool VerifyVerificationCode(string code, string expectedHash)
        {
            var expectedBytes = Convert.FromBase64String(expectedHash);
            var actualBytes = Convert.FromBase64String(HashVerificationCode(code));
            return CryptographicOperations.FixedTimeEquals(actualBytes, expectedBytes);
        }

        private AuthResponse GenerateAuthResponse(User user)
        {
            var token = GenerateJwtToken(user);
            var expires = DateTime.UtcNow.AddHours(24);

            return new AuthResponse
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Token = token,
                ExpiresAt = expires
            };
        }

        private string GenerateJwtToken(User user)
        {
            var signingKey = _config["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT signing key must be configured to issue authentication tokens.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"] ?? "STEMApp",
                audience: _config["Jwt:Audience"] ?? "STEMAppUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
