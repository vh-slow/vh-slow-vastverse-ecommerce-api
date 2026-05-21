using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Suppliers;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Suppliers;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Helpers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class SupplierService : ISupplierService
    {
        private readonly ApplicationDbContext _context;

        public SupplierService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<SupplierResponse>> GetSuppliersAsync(SupplierFilter filter)
        {
            var query = _context.Suppliers.AsNoTracking();

            if (filter.IsDeleted) query = query.Where(s => s.DeletedAt != null);
            else query = query.Where(s => s.DeletedAt == null);

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                var kw = filter.SearchQuery.Trim();
                query = query.Where(s => s.Name.Contains(kw) || (s.Phone != null && s.Phone.Contains(kw)) || (s.Email != null && s.Email.Contains(kw)));
            }

            var totalRecords = await query.CountAsync();
            var items = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(s => new SupplierResponse
                {
                    Id = s.Id,
                    Name = s.Name,
                    ContactName = s.ContactName,
                    LogoUrl = s.LogoUrl,
                    Phone = s.Phone,
                    Email = s.Email,
                    Address = s.Address,
                    TaxCode = s.TaxCode,
                    Status = s.Status,
                    CreatedAt = s.CreatedAt
                }).ToListAsync();

            return new PagedResponse<SupplierResponse>(items, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<SupplierResponse> GetSupplierByIdAsync(int id)
        {
            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
            if (supplier == null) throw new NotFoundException("Nhà cung cấp không tồn tại.");

            return new SupplierResponse
            {
                Id = supplier.Id,
                Name = supplier.Name,
                ContactName = supplier.ContactName,
                LogoUrl = supplier.LogoUrl,
                Phone = supplier.Phone,
                Email = supplier.Email,
                Address = supplier.Address,
                TaxCode = supplier.TaxCode,
                Status = supplier.Status,
                CreatedAt = supplier.CreatedAt
            };
        }

        public async Task<SupplierResponse> CreateSupplierAsync(SupplierRequest request)
        {
            var supplier = new Supplier
            {
                Name = request.Name,
                ContactName = request.ContactName,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address,
                TaxCode = request.TaxCode,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow
            };

            if (request.LogoFile != null)
            {
                supplier.LogoUrl = await FileHelper.UploadFileAsync(request.LogoFile, "suppliers");
            }

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            return await GetSupplierByIdAsync(supplier.Id);
        }

        public async Task<bool> UpdateSupplierAsync(int id, SupplierRequest request)
        {
            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null);
            if (supplier == null) throw new NotFoundException("Nhà cung cấp không tồn tại.");

            supplier.Name = request.Name;
            supplier.ContactName = request.ContactName;
            supplier.Phone = request.Phone;
            supplier.Email = request.Email;
            supplier.Address = request.Address;
            supplier.TaxCode = request.TaxCode;
            supplier.Status = request.Status;
            supplier.UpdatedAt = DateTime.UtcNow;

            if (request.LogoFile != null)
            {
                var newLogo = await FileHelper.UploadFileAsync(request.LogoFile, "suppliers");
                if (!string.IsNullOrEmpty(newLogo)) supplier.LogoUrl = newLogo;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteSupplierAsync(int id)
        {
            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null);
            if (supplier == null) throw new NotFoundException("Nhà cung cấp không tồn tại.");

            bool hasStockIns = await _context.StockIns.AnyAsync(s => s.SupplierId == id);
            if (hasStockIns)
                throw new BadRequestException("Không thể xóa nhà cung cấp đã có lịch sử giao dịch nhập kho.");

            supplier.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreSupplierAsync(int id)
        {
            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt != null);
            if (supplier == null) throw new NotFoundException("Không tìm thấy nhà cung cấp trong thùng rác.");

            supplier.DeletedAt = null;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<SupplierResponse>> GetAllActiveSuppliersForClientAsync()
        {
            var suppliers = await _context.Suppliers
                .AsNoTracking()
                .Where(s => s.DeletedAt == null && s.Status == 1)
                .OrderBy(s => s.Name)
                .Select(s => new SupplierResponse
                {
                    Id = s.Id,
                    Name = s.Name,

                    LogoUrl = s.LogoUrl,

                })
                .ToListAsync();

            return suppliers;
        }
    }
}