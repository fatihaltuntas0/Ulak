using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Ulak.Business.Extensions
{
    public static class BusinessServiceExtensions
    {
        public static IServiceCollection AddBusinessExt(this IServiceCollection services)
        {
            ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;
            services.AddValidatorsFromAssembly(typeof(BusinessServiceExtensions).Assembly);

            return services;
        }
    }
}
