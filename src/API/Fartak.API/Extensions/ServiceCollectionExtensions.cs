using System.Text;
using Fartak.API.Framework;
using Fartak.Application.Extensions.Behaviors.Validation;
using Fartak.Application.Extensions.DependencyInjection;
using Fartak.Infrastructure.SimpleDateTime.DependencyInjection;
using Fartak.Infrastructure.SnowflakeIdGenerators.DependencyInjection;
using Fartak.Infrastructure.SqlServer;
using Fartak.Infrastructure.SqlServer.Auth;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
namespace Fartak.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddWebApiServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new LongToStringJsonConverter()));
            // CORS — فرانت کشاورز روی پورت 5174 (بدون اسلش انتهایی!)
            services.AddCors(options =>
            {
                options.AddPolicy("Frontend", policy => policy
                    .WithOrigins("http://localhost:5174", "http://localhost:3000", "http://localhost:5173", "http://localhost:4000")
                    .AllowAnyHeader()   // لازم برای هدر Authorization و Content-Type
                    .AllowAnyMethod());
            });
            services.AddEndpointsApiExplorer();

            services.AddSwaggerDocumentation();

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            services.AddApplication();

            services.AddSqlServerInfrastructure(configuration);
           // services.AddCachingInfrastructure(configuration);
            services.RegisterSnowflakeIdGeneratorService(1);
            services.RegisterDateTimeProvider();

            var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt section not found in appsettings");

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero   // بدون گشایش پیش‌فرض ۵ دقیقه‌ای — انقضا یعنی انقضا
                };
            });
            return services;
        }
    }

}
