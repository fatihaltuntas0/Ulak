using Ulak.Business.Options;

namespace Ulak.API.Extensions
{
    public static class OptionsServiceExtensions
    {
        public static IServiceCollection AddOptionsExt(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<JwtOptions>()
                .Bind(configuration.GetSection(JwtOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddOptions<SeedOptions>()
                .Bind(configuration.GetSection(SeedOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            return services;
        }
    }
}
