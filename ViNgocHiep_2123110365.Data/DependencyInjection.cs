using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ViNgocHiep_2123110365.Data.Context;

namespace ViNgocHiep_2123110365.Data
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataServices(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            return services;
        }
    }
}