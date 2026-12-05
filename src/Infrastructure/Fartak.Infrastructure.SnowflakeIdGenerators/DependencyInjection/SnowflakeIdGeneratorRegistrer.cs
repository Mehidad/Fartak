using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using IdGen.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace Fartak.Infrastructure.SnowflakeIdGenerators.DependencyInjection
{
    public static class SnowflakeIdGeneratorRegistrer
    {
        public static IServiceCollection RegisterSnowflakeIdGeneratorService(this IServiceCollection services,
                                                                             int idGeneratorId)
        {

            services.AddIdGen(idGeneratorId);
            services.AddSingleton<IIdGenerator<long>, SnowflakeIdGenerator>();
            return services;
        }
    }
}
