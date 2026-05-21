using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Auth;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class PasswordResetService : IPasswordResetService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public PasswordResetService(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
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
    }
}