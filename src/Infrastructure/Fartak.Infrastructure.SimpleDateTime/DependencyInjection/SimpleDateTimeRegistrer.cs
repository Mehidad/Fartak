using Microsoft.Extensions.DependencyInjection;
using Fartak.Application.Contract;

namespace Fartak.Infrastructure.SimpleDateTime.DependencyInjection
{
    public static class SimpleDateTimeRegistrer
    {
        public static IServiceCollection RegisterDateTimeProvider(this IServiceCollection services)
        {
            services.AddTransient<IDateTimeProvider, DateTimeProvider>();
            return services;
        }
    }

}
