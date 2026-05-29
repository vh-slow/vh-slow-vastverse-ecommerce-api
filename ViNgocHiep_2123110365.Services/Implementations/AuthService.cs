using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Auth;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Auth;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthService(ApplicationDbContext context, IConfiguration configuration, IEmailService emailService)
        {
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.DeletedAt == null);

            if (existingUser != null)
                throw new BadRequestException("Email này đã được sử dụng.");

            var defaultRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "User");
            if (defaultRole == null)
                throw new Exception("Hệ thống chưa được thiết lập Role mặc định.");

            var defaultName = request.Email.Split('@')[0];

            var newUser = new User
            {
                Id = Guid.NewGuid(),
                RoleId = defaultRole.Id,
                Name = defaultName,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return new AuthResponse
            {
                Id = newUser.Id,
                Name = newUser.Name,
                Email = newUser.Email,
                Role = defaultRole.Name,
                Token = GenerateJwtToken(newUser, defaultRole.Name)
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.DeletedAt == null);

            if (user == null)
                throw new UnauthorizedException("Email hoặc mật khẩu không chính xác.");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                throw new UnauthorizedException("Email hoặc mật khẩu không chính xác.");

            if (user.Status == UserStatus.Banned)
                throw new ForbiddenException("Tài khoản của bạn đã bị khóa.");

            return new AuthResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.Name,
                Avatar = user.Avatar,
                Token = GenerateJwtToken(user, user.Role.Name)
            };
        }

        private string GenerateNumericOTP()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        public async Task<bool> ProcessForgotPasswordAsync(ForgotPasswordRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email && u.DeletedAt == null);
            if (user == null)
            {
                return true;
            }

            var oldOtps = await _context.PasswordResets
                .Where(p => p.Email == request.Email && !p.IsUsed && p.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();

            foreach (var oldOtp in oldOtps)
            {
                oldOtp.IsUsed = true;
            }

            var newOtp = GenerateNumericOTP();
            var resetRecord = new PasswordReset
            {
                Email = request.Email,
                OtpCode = newOtp,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.PasswordResets.Add(resetRecord);
            await _context.SaveChangesAsync();

            var subject = "Yêu cầu khôi phục mật khẩu - VastVerse";
            var body = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px;'>
                    <h2>Khôi phục mật khẩu</h2>
                    <p>Chào {user.Name},</p>
                    <p>Bạn vừa yêu cầu đặt lại mật khẩu. Vui lòng sử dụng mã OTP gồm 6 chữ số dưới đây:</p>
                    <h3 style='color: #0056b3; font-size: 24px; letter-spacing: 5px;'>{newOtp}</h3>
                    <p>Mã này sẽ hết hạn sau <strong>5 phút</strong>. Tuyệt đối không chia sẻ mã này cho bất kỳ ai.</p>
                </div>";

            await _emailService.SendEmailAsync(request.Email, subject, body);

            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var resetRecord = await _context.PasswordResets
                .Where(p => p.Email == request.Email && p.OtpCode == request.OtpCode)
                .OrderByDescending(p => p.CreatedAt)
                .FirstOrDefaultAsync();

            if (resetRecord == null || resetRecord.IsUsed)
                throw new BadRequestException("Mã OTP không chính xác hoặc đã được sử dụng.");

            if (resetRecord.ExpiresAt < DateTime.UtcNow)
                throw new BadRequestException("Mã OTP đã hết hạn. Vui lòng yêu cầu gửi lại mã mới.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null) throw new NotFoundException("Tài khoản không tồn tại.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            resetRecord.IsUsed = true;

            await _context.SaveChangesAsync();
            return true;
        }

        private string GenerateJwtToken(User user, string roleName)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? throw new Exception("Thiếu cấu hình JwtSettings:SecretKey");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, roleName)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(int.Parse(jwtSettings["ExpiryHours"] ?? "24")),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}