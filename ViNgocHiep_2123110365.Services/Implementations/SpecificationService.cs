using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Specifications;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Specifications;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class SpecificationService : ISpecificationService
    {
        private readonly ApplicationDbContext _context;

        public SpecificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<SpecificationResponse>> GetSpecificationsAsync(PaginationFilter filter)
        {
            var query = _context.Specifications.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                var kw = filter.SearchQuery.Trim();
                query = query.Where(s => s.Name.Contains(kw));
            }

            var totalRecords = await query.CountAsync();

            var items = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(s => new SpecificationResponse
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToListAsync();

            return new PagedResponse<SpecificationResponse>(items, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<SpecificationResponse> GetSpecificationByIdAsync(int id)
        {
            var spec = await _context.Specifications.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

            if (spec == null)
                throw new NotFoundException("Thông số không tồn tại.");

            return new SpecificationResponse
            {
                Id = spec.Id,
                Name = spec.Name
            };
        }

        public async Task<SpecificationResponse> CreateSpecificationAsync(SpecificationRequest request)
        {
            var spec = new Specification
            {
                Name = request.Name,
                CreatedAt = DateTime.UtcNow
            };

            _context.Specifications.Add(spec);
            await _context.SaveChangesAsync();

            return new SpecificationResponse
            {
                Id = spec.Id,
                Name = spec.Name
            };
        }

        public async Task<bool> UpdateSpecificationAsync(int id, SpecificationRequest request)
        {
            var spec = await _context.Specifications.FindAsync(id);

            if (spec == null)
                throw new NotFoundException("Thông số không tồn tại.");

            spec.Name = request.Name;
            spec.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteSpecificationAsync(int id)
        {
            var spec = await _context.Specifications.FindAsync(id);

            if (spec == null)
                throw new NotFoundException("Thông số không tồn tại.");

            bool hasProductValues = await _context.ProductSpecValues.AnyAsync(psv => psv.SpecificationId == id);
            if (hasProductValues)
                throw new BadRequestException("Không thể xóa thông số này vì đang có sản phẩm sử dụng.");

            _context.Specifications.Remove(spec);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProductSpecResponse>> GetSpecsByProductIdAsync(int productId)
        {
            return await _context.ProductSpecValues
                .Include(psv => psv.Specification)
                .Where(psv => psv.ProductId == productId)
                .AsNoTracking()
                .Select(psv => new ProductSpecResponse
                {
                    SpecificationId = psv.SpecificationId,
                    SpecificationName = psv.Specification.Name,
                    Value = psv.Value
                })
                .ToListAsync();
        }

        public async Task<bool> UpdateProductSpecsAsync(int productId, List<ProductSpecRequest> requests)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId && p.DeletedAt == null);
            if (product == null)
                throw new NotFoundException("Sản phẩm không tồn tại.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var oldSpecs = await _context.ProductSpecValues.Where(psv => psv.ProductId == productId).ToListAsync();
                _context.ProductSpecValues.RemoveRange(oldSpecs);

                var newSpecs = requests.Select(r => new ProductSpecValue
                {
                    ProductId = productId,
                    SpecificationId = r.SpecificationId,
                    Value = r.Value,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                _context.ProductSpecValues.AddRange(newSpecs);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}