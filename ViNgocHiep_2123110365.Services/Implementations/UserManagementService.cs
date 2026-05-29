using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Users;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Users;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class UserManagementService : IUserManagementService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public UserManagementService(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<PagedResponse<AdminUserResponse>> GetUsersAsync(AdminUserFilter filter)
        {
            var query = _context.Users
                .Include(u => u.Role)
                .Where(u => u.DeletedAt == null)
                .AsNoTracking();

            if (filter.RoleId.HasValue)
                query = query.Where(u => u.RoleId == filter.RoleId.Value);

            if (filter.Status.HasValue)
                query = query.Where(u => u.Status == filter.Status.Value);

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                string kw = filter.SearchQuery.Trim();
                query = query.Where(u => u.Name.Contains(kw) ||
                                         u.Email.Contains(kw) ||
                                         (u.Phone != null && u.Phone.Contains(kw)));
            }

            var totalRecords = await query.CountAsync();

            var users = await query
                .OrderByDescending(u => u.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(u => new AdminUserResponse
                {
                    Id = u.Id,
                    Name = u.Name,
                    Avatar = u.Avatar,
                    Email = u.Email,
                    Phone = u.Phone,
                    RoleName = u.Role.Name,
                    Status = u.Status.ToString(),
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return new PagedResponse<AdminUserResponse>(users, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<AdminUserDetailResponse> GetUserDetailAsync(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.UserAddresses)
                .Include(u => u.Orders)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id && u.DeletedAt == null);

            if (user == null) throw new NotFoundException("Tài khoản không tồn tại.");

            int totalOrders = user.Orders.Count(o => o.Status != OrderStatus.Canceled && o.Status != OrderStatus.PaymentFailed);
            decimal totalSpent = user.Orders
                .Where(o => o.Status == OrderStatus.Delivered)
                .Sum(o => o.TotalAmount);

            return new AdminUserDetailResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                Avatar = user.Avatar,
                RoleName = user.Role.Name,
                Status = user.Status.ToString(),
                CreatedAt = user.CreatedAt,
                TotalOrders = totalOrders,
                TotalSpent = totalSpent,
                Addresses = user.UserAddresses.Select(a => new UserAddressResponse
                {
                    Id = a.Id,
                    ReceiverName = a.ReceiverName,
                    ReceiverPhone = a.ReceiverPhone,
                    Province = a.Province,
                    District = a.District,
                    Ward = a.Ward,
                    StreetDetail = a.StreetDetail,
                    IsDefault = a.IsDefault,
                    Latitude = a.Latitude,
                    Longitude = a.Longitude
                }).OrderByDescending(a => a.IsDefault).ToList()
            };
        }

        public async Task<AdminUserResponse> CreateUserAsync(CreateUserRequest request)
        {
            if (request.RoleId == 1)
                throw new BadRequestException("Không được phép thăng cấp tài khoản khác lên Admin tối cao.");
            bool isEmailExist = await _context.Users.AnyAsync(u => u.Email == request.Email && u.DeletedAt == null);
            if (isEmailExist) throw new BadRequestException("Email này đã được sử dụng.");

            bool isRoleExist = await _context.Roles.AnyAsync(r => r.Id == request.RoleId);
            if (!isRoleExist) throw new BadRequestException("Role không hợp lệ.");

            string rawPassword = Guid.NewGuid().ToString("N").Substring(0, 8) + "@A1a";

            var newUser = new User
            {
                Name = request.Name,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(rawPassword),
                Phone = request.Phone,
                RoleId = request.RoleId,
                Status = UserStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            var role = await _context.Roles.FirstAsync(r => r.Id == newUser.RoleId);

            string emailSubject = "Tài khoản nội bộ VastVerse đã được khởi tạo";
            string emailBody = $@"
                <h3>Xin chào {newUser.Name},</h3>
                <p>Tài khoản truy cập hệ thống quản trị VastVerse của bạn đã được khởi tạo thành công.</p>
                <p><b>Email đăng nhập:</b> {newUser.Email}</p>
                <p><b>Mật khẩu tạm thời:</b> <span style='color:red; font-size:18px;'>{rawPassword}</span></p>
                <p>Vì lý do bảo mật, vui lòng đăng nhập và đổi mật khẩu ngay trong lần sử dụng đầu tiên.</p>
                <br/>
                <p>Trân trọng,<br/>VastVerse System Admin</p>";

            try
            {
                await _emailService.SendEmailAsync(newUser.Email, emailSubject, emailBody);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi gửi email cấp tài khoản: {ex.Message}");
            }

            return new AdminUserResponse
            {
                Id = newUser.Id,
                Name = newUser.Name,
                Email = newUser.Email,
                Phone = newUser.Phone,
                RoleName = role.Name,
                Status = newUser.Status.ToString(),
                CreatedAt = newUser.CreatedAt
            };
        }

        public async Task<bool> UpdateUserAsync(Guid id, AdminUpdateUserRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.DeletedAt == null);
            if (user == null) throw new NotFoundException("Tài khoản không tồn tại.");

            user.Name = request.Name;
            user.Phone = request.Phone;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChangeUserStatusAsync(Guid id, ChangeUserStatusRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.DeletedAt == null);
            if (user == null) throw new NotFoundException("Tài khoản không tồn tại.");

            if (user.RoleId == 1)
                throw new BadRequestException("Không thể khóa tài khoản quản trị viên cấp cao nhất.");

            user.Status = request.Status;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChangeUserRoleAsync(Guid id, ChangeUserRoleRequest request)
        {
            if (request.RoleId == 1)
                throw new BadRequestException("Không được phép thăng cấp tài khoản khác lên Admin tối cao.");
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.DeletedAt == null);
            if (user == null) throw new NotFoundException("Tài khoản không tồn tại.");

            bool isRoleExist = await _context.Roles.AnyAsync(r => r.Id == request.RoleId);
            if (!isRoleExist) throw new BadRequestException("Role không hợp lệ.");

            if (user.RoleId == 1)
                throw new BadRequestException("Không thể thay đổi quyền của tài khoản quản trị viên cấp cao nhất.");

            user.RoleId = request.RoleId;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}