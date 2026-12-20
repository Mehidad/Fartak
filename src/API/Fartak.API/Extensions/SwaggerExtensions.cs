using System.Collections.Generic;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace Fartak.API.Extensions
{
    public static class SwaggerExtensions
    {
        // دسته‌بندی تمیز Swagger UI بر اساس حوزه/نقش به‌جای نام خام کنترلرها.
        // پیشوند عددی فارسی، ترتیب گروه‌ها را در UI هم تضمین می‌کند (مستقل از مرتب‌سازی الفبایی).
        private static readonly Dictionary<string, string> ControllerToTag = new()
        {
            ["Auth"] = "۱- احراز هویت و کاربران",
            ["Users"] = "۱- احراز هویت و کاربران",
            ["Roles"] = "۱- احراز هویت و کاربران",
            ["Farmers"] = "۲- کشاورز — پروفایل",
            ["SupplyRequests"] = "۳- کشاورز — درخواست نهاده",
            ["Experts"] = "۴- کارشناس — پرونده‌های من",
            ["Notifications"] = "۵- اعلان‌ها",
            ["Lookups"] = "۶- فهرست‌های پایه",
            ["Catalog"] = "۶- فهرست‌های پایه",
            ["AdminUsers"] = "۷- ادمین — کاربران و کارشناس‌ها",
            ["AdminExperts"] = "۷- ادمین — کاربران و کارشناس‌ها",
            ["AdminSupplyRequests"] = "۸- ادمین — درخواست‌های نهاده",
        };

        // ترتیب و توضیح گروه‌ها در Swagger UI (با DocumentFilter به ریشهٔ سند اضافه می‌شود)
        private static readonly (string Name, string Description)[] OrderedTags =
        {
            ("۱- احراز هویت و کاربران", "OTP، توکن، رفرش توکن، نقش‌ها و جستجوی کاربران"),
            ("۲- کشاورز — پروفایل", "خلاصه و ویرایش پروفایل کشاورز"),
            ("۳- کشاورز — درخواست نهاده", "ثبت/پیش‌نویس/ثبت نهایی/لغو درخواست نهاده — ثبت نهایی مچ خودکار کارشناس را اجرا می‌کند"),
            ("۴- کارشناس — پرونده‌های من", "پرونده‌های تخصیص‌یافته به کارشناس جاری"),
            ("۵- اعلان‌ها", "اعلان‌های درون‌برنامه‌ای همهٔ نقش‌ها"),
            ("۶- فهرست‌های پایه", "lookups و کاتالوگ (رقم گندم، نیازها، تخصص کارشناس و ...)"),
            ("۷- ادمین — کاربران و کارشناس‌ها", "جستجوی کاربران، تخصیص نقش و ثبت/ویرایش پروفایل کارشناس (تخصص، مکان، ظرفیت، اجازهٔ فعالیت)"),
            ("۸- ادمین — درخواست‌های نهاده", "فهرست درخواست‌ها با وضعیت مچ، کاندیدهای رتبه‌بندی‌شده و تخصیص دستی کارشناس"),
        };

        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Fartak Web API",
                    Version = "v1",
                    Description = "وب API پلتفرم کشاورزی فرتاک — درخواست نهاده، مچ‌کردن و تخصیص کارشناس. " +
                                  "احراز هویت: POST /api/auth/send-otp سپس POST /api/auth/login و هدر Bearer JWT. " +
                                  "شناسه‌های اسنوفلِیک در پاسخ‌ها به‌صورت رشتهٔ JSON برمی‌گردند."
                });

                // گروه‌بندی endpoint ها با نام حوزه به‌جای نام کنترلر
                options.TagActionsBy(api =>
                {
                    var controller = api.ActionDescriptor.RouteValues.TryGetValue("controller", out var name)
                        ? name ?? string.Empty
                        : string.Empty;

                    return new[] { ControllerToTag.TryGetValue(controller, out var tag) ? tag : controller };
                });

                // ترتیب و توضیح گروه‌ها در ریشهٔ سند OpenAPI
                options.DocumentFilter<OrderedTagsDocumentFilter>();

                // using های جدید: Microsoft.AspNetCore.Authentication.JwtBearer و System.Security.Claims
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "فقط توکن را بگذار، بدون کلمه Bearer"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
{
    {
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
        },
        Array.Empty<string>()
    }
});
            });

            return services;
        }

        public static WebApplication UseSwaggerDocumentation(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Fartak Web API v1");
                options.RoutePrefix = string.Empty;
                options.DocExpansion(DocExpansion.None);      // گروه‌ها به‌صورت بسته باز شوند
                options.DefaultModelsExpandDepth(-1);         // بخش Schemas در انتها مخفی شود
                options.DisplayRequestDuration();             // نمایش مدت پاسخ هر endpoint
                options.EnablePersistAuthorization();         // توکن بعد از رفرش صفحه بماند
            });

            return app;
        }

        private sealed class OrderedTagsDocumentFilter : IDocumentFilter
        {
            public void Apply(OpenApiDocument document, DocumentFilterContext context)
            {
                var tags = new List<OpenApiTag>();
                foreach (var (name, description) in OrderedTags)
                    tags.Add(new OpenApiTag { Name = name, Description = description });

                // تگ‌های خارج از نقشهٔ کنترلرها (مثل کنترلرهای تست) بعد از گروه‌های اصلی می‌آیند
                var declared = new HashSet<string>(ControllerToTag.Values);
                foreach (var path in document.Paths.Values)
                {
                    if (path.Operations is null)
                        continue;

                    foreach (var operation in path.Operations.Values)
                    {
                        if (operation.Tags is null)
                            continue;

                        foreach (var tag in operation.Tags)
                            if (!declared.Contains(tag.Name) && tags.All(t => t.Name != tag.Name))
                                tags.Add(new OpenApiTag { Name = tag.Name });
                    }
                }

                document.Tags = tags;
            }
        }
    }
}
