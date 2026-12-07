using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace Ulak.Business.Extensions
{
    public static class BusinessServiceExtensions
    {
        public static IServiceCollection AddBusinessExt(this IServiceCollection services)
        {
            ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;
            services.AddValidatorsFromAssembly(typeof(BusinessServiceExtensions).Assembly);

            var mapsterConfig = new TypeAdapterConfig();
            mapsterConfig.Scan(typeof(BusinessServiceExtensions).Assembly);

            services.AddSingleton(mapsterConfig);
            services.AddScoped<IMapper, ServiceMapper>();

            return services;
        }
    }
}
