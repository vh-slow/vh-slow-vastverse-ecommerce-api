using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Services.DTOs.Filters;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Warehouses;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Warehouses;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class WarehouseService : IWarehouseService
    {
        private readonly ApplicationDbContext _context;

        public WarehouseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<WarehouseResponse>> GetWarehousesPaginationAsync(WarehouseFilter filter)
        {
            var query = _context.Warehouses.IgnoreQueryFilters().AsNoTracking();

            if (filter.IsDeleted) query = query.Where(w => w.DeletedAt != null);
            else query = query.Where(w => w.DeletedAt == null);

            if (filter.IsActive.HasValue)
                query = query.Where(w => w.IsActive == filter.IsActive.Value);

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                var kw = filter.SearchQuery.Trim().ToLower();
                query = query.Where(w => w.Name.ToLower().Contains(kw) ||
                                         w.ContactName.ToLower().Contains(kw) ||
                                         w.ContactPhone.Contains(kw));
            }

            var totalRecords = await query.CountAsync();
            var items = await query
                .OrderByDescending(w => w.IsActive)
                .ThenByDescending(w => w.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(w => new WarehouseResponse
                {
                    Id = w.Id,
                    Name = w.Name,
                    ContactName = w.ContactName,
                    ContactPhone = w.ContactPhone,
                    AddressDetail = w.AddressDetail,
                    ProvinceId = w.ProvinceId,
                    DistrictId = w.DistrictId,
                    WardCode = w.WardCode,
                    IsActive = w.IsActive,
                    CreatedAt = w.CreatedAt,
                    UpdatedAt = w.UpdatedAt
                }).ToListAsync();

            return new PagedResponse<WarehouseResponse>(items, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<WarehouseResponse?> GetActiveWarehouseAsync()
        {
            var activeWarehouse = await _context.Warehouses
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.IsActive && w.DeletedAt == null);

            if (activeWarehouse == null) return null;

            return MapToResponse(activeWarehouse);
        }

        public async Task<WarehouseResponse> GetWarehouseByIdAsync(int id)
        {
            var warehouse = await _context.Warehouses.FirstOrDefaultAsync(w => w.Id == id);
            if (warehouse == null) throw new NotFoundException("Kho hàng không tồn tại.");

            return MapToResponse(warehouse);
        }

        public async Task<WarehouseResponse> CreateWarehouseAsync(WarehouseRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (request.IsActive)
                {
                    var activeWarehouses = await _context.Warehouses.Where(w => w.IsActive && w.DeletedAt == null).ToListAsync();
                    foreach (var w in activeWarehouses)
                    {
                        w.IsActive = false;
                        _context.Warehouses.Update(w);
                    }
                }

                var newWarehouse = new Warehouse
                {
                    Name = request.Name,
                    ContactName = request.ContactName,
                    ContactPhone = request.ContactPhone,
                    AddressDetail = request.AddressDetail,
                    ProvinceId = request.ProvinceId,
                    DistrictId = request.DistrictId,
                    WardCode = request.WardCode,
                    IsActive = request.IsActive,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Warehouses.Add(newWarehouse);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return MapToResponse(newWarehouse);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateWarehouseAsync(int id, WarehouseRequest request)
        {
            var warehouse = await _context.Warehouses.FirstOrDefaultAsync(w => w.Id == id && w.DeletedAt == null);
            if (warehouse == null) throw new NotFoundException("Kho hàng không tồn tại hoặc đã bị xóa.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (request.IsActive && !warehouse.IsActive)
                {
                    var activeWarehouses = await _context.Warehouses.Where(w => w.IsActive && w.Id != id && w.DeletedAt == null).ToListAsync();
                    foreach (var w in activeWarehouses)
                    {
                        w.IsActive = false;
                        _context.Warehouses.Update(w);
                    }
                }

                warehouse.Name = request.Name;
                warehouse.ContactName = request.ContactName;
                warehouse.ContactPhone = request.ContactPhone;
                warehouse.AddressDetail = request.AddressDetail;
                warehouse.ProvinceId = request.ProvinceId;
                warehouse.DistrictId = request.DistrictId;
                warehouse.WardCode = request.WardCode;
                warehouse.IsActive = request.IsActive;
                warehouse.UpdatedAt = DateTime.UtcNow;

                _context.Warehouses.Update(warehouse);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteWarehouseAsync(int id)
        {
            var warehouse = await _context.Warehouses.FirstOrDefaultAsync(w => w.Id == id && w.DeletedAt == null);
            if (warehouse == null) throw new NotFoundException("Kho hàng không tồn tại.");

            if (warehouse.IsActive)
            {
                throw new BadRequestException("Không thể xóa kho đang hoạt động. Vui lòng chuyển kho khác sang hoạt động trước khi xóa kho này.");
            }

            warehouse.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreWarehouseAsync(int id)
        {
            var warehouse = await _context.Warehouses.FirstOrDefaultAsync(w => w.Id == id && w.DeletedAt != null);
            if (warehouse == null) throw new NotFoundException("Không tìm thấy kho hàng trong thùng rác.");

            warehouse.DeletedAt = null;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetActiveWarehouseAsync(int id)
        {
            var warehouse = await _context.Warehouses.FirstOrDefaultAsync(w => w.Id == id && w.DeletedAt == null);
            if (warehouse == null) throw new NotFoundException("Không tìm thấy kho hàng hoặc kho đã bị xóa.");

            if (warehouse.IsActive) return true;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var activeWarehouses = await _context.Warehouses.Where(w => w.IsActive && w.DeletedAt == null).ToListAsync();
                foreach (var w in activeWarehouses)
                {
                    w.IsActive = false;
                    _context.Warehouses.Update(w);
                }

                warehouse.IsActive = true;
                warehouse.UpdatedAt = DateTime.UtcNow;
                _context.Warehouses.Update(warehouse);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private WarehouseResponse MapToResponse(Warehouse w)
        {
            return new WarehouseResponse
            {
                Id = w.Id,
                Name = w.Name,
                ContactName = w.ContactName,
                ContactPhone = w.ContactPhone,
                AddressDetail = w.AddressDetail,
                ProvinceId = w.ProvinceId,
                DistrictId = w.DistrictId,
                WardCode = w.WardCode,
                IsActive = w.IsActive,
                CreatedAt = w.CreatedAt,
                UpdatedAt = w.UpdatedAt
            };
        }
    }
}