using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Ulak.Business.Options;
using Ulak.Entity.Entities;

namespace Ulak.API.Extensions
{
    public static class AuthenticationServiceExtensions
    {
        public static IServiceCollection AddJwtAuthenticationExt(this IServiceCollection services)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();

            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwtOptions>>((baerer, jwtOptions) =>
                {
                    var jwt = jwtOptions.Value;
                    baerer.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                        ClockSkew = TimeSpan.Zero,
                        NameClaimType = ClaimTypes.NameIdentifier,
                        RoleClaimType = ClaimTypes.Role
                    };

                    baerer.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = EnsureUserIsStillActiveAsync
                    };
                });
            return services;
        }

        private static async Task EnsureUserIsStillActiveAsync(TokenValidatedContext context)
        {
            var userIdValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdValue, out var userId))
            {
                context.Fail("Invalid user id claim.");
                return;
            }

            var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<AppUser>>();

            var status = await userManager.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new { u.IsActive, u.ExpiresAt })
                .FirstOrDefaultAsync(context.HttpContext.RequestAborted);

            var isUsable = status is not null
                && status.IsActive
                && (status.ExpiresAt is null || status.ExpiresAt > DateTime.UtcNow);

            if (!isUsable)
            {
                context.Fail("User is inactive, expired or no longer exists.");
            }
        }
    }
}
