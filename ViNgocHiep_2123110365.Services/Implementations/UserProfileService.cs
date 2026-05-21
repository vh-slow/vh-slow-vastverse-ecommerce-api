using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Users;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Users;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Helpers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class UserProfileService : IUserProfileService
    {
        private readonly ApplicationDbContext _context;

        public UserProfileService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserProfileResponse> GetMyProfileAsync(Guid userId)
        {
            var user = await _context.Users
                .Include(u => u.UserAddresses)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId && u.DeletedAt == null);

            if (user == null) throw new NotFoundException("Tài khoản không tồn tại.");

            return new UserProfileResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                Avatar = user.Avatar,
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

        public async Task<bool> UpdateProfileAsync(Guid userId, UpdateProfileRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.DeletedAt == null);
            if (user == null) throw new NotFoundException("Tài khoản không tồn tại.");

            user.Name = request.Name;
            user.Phone = request.Phone;

            if (request.AvatarFile != null)
            {
                var avatarUrl = await FileHelper.UploadFileAsync(request.AvatarFile, "avatars");
                if (!string.IsNullOrEmpty(avatarUrl))
                {
                    user.Avatar = avatarUrl;
                }
            }

            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.DeletedAt == null);
            if (user == null) throw new NotFoundException("Tài khoản không tồn tại.");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.OldPassword, user.Password);
            if (!isPasswordValid) throw new BadRequestException("Mật khẩu hiện tại không chính xác.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<UserAddressResponse>> GetMyAddressesAsync(Guid userId)
        {
            return await _context.UserAddresses
                .Where(a => a.UserId == userId)
                .AsNoTracking()
                .OrderByDescending(a => a.IsDefault)
                .Select(a => new UserAddressResponse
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
                })
                .ToListAsync();
        }

        public async Task<UserAddressResponse> GetAddressDetailAsync(Guid userId, int addressId)
        {
            var address = await _context.UserAddresses
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

            if (address == null)
                throw new NotFoundException("Địa chỉ không tồn tại hoặc không thuộc quyền sở hữu của bạn.");

            return new UserAddressResponse
            {
                Id = address.Id,
                ReceiverName = address.ReceiverName,
                ReceiverPhone = address.ReceiverPhone,
                Province = address.Province,
                District = address.District,
                Ward = address.Ward,
                StreetDetail = address.StreetDetail,
                IsDefault = address.IsDefault,
                Latitude = address.Latitude,
                Longitude = address.Longitude
            };
        }

        private async Task HandleDefaultAddressLogicAsync(Guid userId, bool isRequestDefault)
        {
            if (isRequestDefault)
            {
                var existingDefaults = await _context.UserAddresses
                    .Where(a => a.UserId == userId && a.IsDefault)
                    .ToListAsync();

                foreach (var addr in existingDefaults)
                {
                    addr.IsDefault = false;
                }
            }
        }

        public async Task<UserAddressResponse> AddAddressAsync(Guid userId, UserAddressRequest request)
        {
            bool hasAddress = await _context.UserAddresses.AnyAsync(a => a.UserId == userId);
            bool isDefault = !hasAddress || request.IsDefault;

            await HandleDefaultAddressLogicAsync(userId, isDefault);

            var newAddress = new UserAddress
            {
                UserId = userId,
                ReceiverName = request.ReceiverName,
                ReceiverPhone = request.ReceiverPhone,
                Province = request.Province,
                District = request.District,
                Ward = request.Ward,
                StreetDetail = request.StreetDetail,
                IsDefault = isDefault,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                CreatedAt = DateTime.UtcNow
            };

            _context.UserAddresses.Add(newAddress);
            await _context.SaveChangesAsync();

            return new UserAddressResponse
            {
                Id = newAddress.Id,
                ReceiverName = newAddress.ReceiverName,
                ReceiverPhone = newAddress.ReceiverPhone,
                Province = newAddress.Province,
                District = newAddress.District,
                Ward = newAddress.Ward,
                StreetDetail = newAddress.StreetDetail,
                IsDefault = newAddress.IsDefault,
                Latitude = newAddress.Latitude,
                Longitude = newAddress.Longitude
            };
        }

        public async Task<bool> UpdateAddressAsync(Guid userId, int addressId, UserAddressRequest request)
        {
            var address = await _context.UserAddresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
            if (address == null) throw new NotFoundException("Địa chỉ không tồn tại.");

            await HandleDefaultAddressLogicAsync(userId, request.IsDefault);

            address.ReceiverName = request.ReceiverName;
            address.ReceiverPhone = request.ReceiverPhone;
            address.Province = request.Province;
            address.District = request.District;
            address.Ward = request.Ward;
            address.StreetDetail = request.StreetDetail;
            address.Latitude = request.Latitude;
            address.Longitude = request.Longitude;

            if (address.IsDefault && !request.IsDefault)
                throw new BadRequestException("Không thể gỡ bỏ địa chỉ mặc định. Vui lòng đặt địa chỉ khác làm mặc định trước.");

            address.IsDefault = request.IsDefault;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetDefaultAddressAsync(Guid userId, int addressId)
        {
            var address = await _context.UserAddresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
            if (address == null) throw new NotFoundException("Địa chỉ không tồn tại.");

            await HandleDefaultAddressLogicAsync(userId, true);
            address.IsDefault = true;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAddressAsync(Guid userId, int addressId)
        {
            var address = await _context.UserAddresses.FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
            if (address == null) throw new NotFoundException("Địa chỉ không tồn tại.");

            if (address.IsDefault)
                throw new BadRequestException("Không thể xóa địa chỉ đang được đặt làm mặc định. Vui lòng thiết lập mặc định cho địa chỉ khác trước.");

            _context.UserAddresses.Remove(address);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}