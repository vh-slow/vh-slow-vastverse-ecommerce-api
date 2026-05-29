using Microsoft.Extensions.DependencyInjection;
using ViNgocHiep_2123110365.Services.Implementations;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();

            services.AddScoped<ICartService, CartService>();

            services.AddScoped<IStockInService, StockInService>();

            services.AddScoped<IUserProfileService, UserProfileService>();

            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ISpecificationService, SpecificationService>();
            services.AddScoped<ISupplierService, SupplierService>();

            services.AddScoped<IBannerService, BannerService>();

            services.AddScoped<IRecommendationService, RecommendationService>();

            services.AddScoped<ITeamMemberService, TeamMemberService>();
            services.AddScoped<ITeamMemberService, TeamMemberService>();

            services.AddScoped<IEmailService, EmailService>();

            services.AddScoped<ICacheService, CacheService>();

            services.AddScoped<IWarehouseService, WarehouseService>();

            services.AddHttpClient<IShippingService, GhnShippingService>();

            services.AddScoped<IVnPayService, VnPayService>();

            services.AddScoped<ICleanupJobService, CleanupJobService>();

            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IUserManagementService, UserManagementService>();

            services.AddScoped<IAuditLogService, AuditLogService>();

            services.AddScoped<IDashboardService, DashboardService>();

            return services;
        }
    }
}