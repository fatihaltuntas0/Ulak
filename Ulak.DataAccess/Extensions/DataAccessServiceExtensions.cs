using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ulak.DataAccess.Contexts;
using Ulak.DataAccess.Interceptors;
using Ulak.DataAccess.Repositories;

namespace Ulak.DataAccess.Extensions
{
    public static class DataAccessServiceExtensions
    {

        public static IServiceCollection AddDataAccessExt(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<AuditInterceptor>();

            services.AddDbContext<AppDbContext>((sp, options) =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                .AddInterceptors(sp.GetRequiredService<AuditInterceptor>()));

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.Scan(scan => scan
            .FromAssemblyOf<AppDbContext>()
            .AddClasses(c => c.Where(t => t.Name.EndsWith("Repository") && !t.IsGenericTypeDefinition))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

            return services;
        }
    }
}
