using Microsoft.AspNetCore.Mvc;
using Fartak.Application.Extensions.DependencyInjection;
using Fartak.Infrastructure.SqlServer;
using Fartak.Infrastructure.SnowflakeIdGenerators.DependencyInjection;
using Fartak.Infrastructure.SimpleDateTime.DependencyInjection;
using Fartak.Application.Extensions.Behaviors.Validation;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
namespace Fartak.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddWebApiServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddControllers();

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
            return services;
        }
    }

}
