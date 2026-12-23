using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Application.Contract;
using Fartak.Domain.Role.Repository;
using Fartak.Infrastructure.SqlServer.Role;
using Fartak.Infrastructure.SqlServer.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fartak.Infrastructure.SqlServer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddSqlServerInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("connection string not found");

            services.AddDbContext<FartakDbContext>(opt =>
                opt.UseSqlServer(connectionString, sql =>
                    sql.MigrationsAssembly(typeof(FartakDbContext).Assembly.FullName)
                )
            );
            services.AddTransient<IRoleRepository, RoleRepository>();
            services.AddScoped<Fartak.Domain.User.Repository.IUserRepository, User.UserRepository>();
            services.AddTransient<Fartak.Domain.SupplyRequest.Repository.ISupplyRequestRepository, SupplyRequest.SupplyRequestRepository>();

            // مچ‌کردن و تخصیص کارشناس به درخواست نهاده
            services.AddScoped<Fartak.Application.Contract.IExpertMatchingService, Fartak.Application.SupplyRequests.Matching.ExpertMatchingService>();
            services.AddScoped<Fartak.Application.SupplyRequests.Assignment.ISupplyRequestAssignmentService, Fartak.Application.SupplyRequests.Assignment.SupplyRequestAssignmentService>();

            services.Configure<Auth.JwtOptions>(configuration.GetSection(Auth.JwtOptions.SectionName));

            services.AddScoped<Fartak.Application.Contract.ITokenService, Auth.JwtTokenGenerator>();
            services.AddScoped<Fartak.Application.Contract.ISmsOtpSender, Auth.SmsOtpSender>();
            services.AddScoped<Fartak.Application.Contract.ISmsSender, Auth.SmsSender>();

            // ذخیرهٔ فایل (عکس بازدید و پیوست‌ها) — ریشه از appsettings: FileStorage:Root
            services.AddSingleton<Fartak.Application.Contract.IFileStorage>(
                sp => new Storage.LocalFileStorage(configuration["FileStorage:Root"]));

            services.AddTransient<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<FartakDbContext>());
            return services;
        }
    }
}
