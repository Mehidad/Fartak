using System.Collections.Generic;
using Microsoft.OpenApi.Models;
using System.Linq;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace Fartak.API.Extensions
{
    // دسته‌بندی تمیز Swagger UI:
    //   - دراپ‌داون بالای صفحه («Select a definition») بین چهار سند جابه‌جا می‌شود: همه، کشاورز، کارشناس، ادمین
    //   - درون هر سند، endpointها با تگ فارسی و ترتیب ثابت گروه‌بندی می‌شوند
    //   - لینک مستقیم هر پنل: /?urls.primaryName=all یا farmer یا expert یا admin
    public static class SwaggerExtensions
    {
        // نگاشت کنترلر → گروه تگ (پیشوند عددی، ترتیب گروه‌ها را در UI تضمین می‌کند)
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

        // ترتیب و توضیح گروه‌ها در ریشهٔ هر سند (با DocumentFilter اضافه می‌شود)
        private static readonly (string Name, string Description)[] TagDescriptions =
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
                // چهار سند بر اساس نقش — dropdown بالای صفحه بین آن‌ها جابه‌جا می‌شود
                options.SwaggerDoc("all", new OpenApiInfo
                {
                    Title = "Fartak Web API",
                    Version = "v1",
                    Description = "همهٔ endpoint ها در یک سند — کشاورز، کارشناس و ادمین. " +
                                  "احراز هویت: POST /api/auth/send-otp سپس POST /api/auth/login و هدر Bearer JWT. " +
                                  "شناسه‌های اسنوفلِیک در پاسخ‌ها به‌صورت رشتهٔ JSON برمی‌گردند."
                });
                options.SwaggerDoc("farmer", new OpenApiInfo
                {
                    Title = "Fartak — پنل کشاورز",
                    Version = "v1",
                    Description = "OTP و توکن، پروفایل کشاورز، درخواست نهاده (پیش‌نویس/ثبت نهایی/لغو) و فهرست‌های پایه."
                });
                options.SwaggerDoc("expert", new OpenApiInfo
                {
                    Title = "Fartak — پنل کارشناس",
                    Version = "v1",
                    Description = "OTP و توکن، «پرونده‌های من» و اعلان‌ها."
                });
                options.SwaggerDoc("admin", new OpenApiInfo
                {
                    Title = "Fartak — پنل ادمین",
                    Version = "v1",
                    Description = "جستجوی کاربران، تخصیص نقش، ثبت/ویرایش کارشناس (تخصص، مکان، ظرفیت، اجازهٔ فعالیت)، " +
                                  "مدیریت درخواست‌های نهاده و تخصیص دستی کارشناس."
                });

                // گروه‌بندی endpoint ها با نام حوزه به‌جای نام خام کنترلر
                options.TagActionsBy(api =>
                {
                    var controller = api.ActionDescriptor.RouteValues.TryGetValue("controller", out var name)
                        ? name ?? string.Empty
                        : string.Empty;

                    return new[] { ControllerToTag.TryGetValue(controller, out var tag) ? tag : controller };
                });

                // هر endpoint فقط در سند نقش خودش می‌آید؛ کنترلرهای مشترک (Auth/Lookups/Notifications/Catalog
                // با GroupName=shared) در همهٔ سندها تکرار می‌شوند؛ سند all همه را دارد
                options.DocInclusionPredicate((docName, apiDesc) =>
                {
                    if (docName == "all")
                        return true;

                    var group = apiDesc.GroupName;
                    return group == docName || group == "shared";
                });

                // ترتیب و توضیح گروه‌ها در ریشهٔ هر سند
                options.DocumentFilter<OrderedTagsDocumentFilter>();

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
                options.RoutePrefix = string.Empty;
                // ترتیبِ ثبت = ترتیبِ dropdown؛ پیش‌فرض: «همه» (سند اول)
                options.SwaggerEndpoint("/swagger/all/swagger.json", "همه");
                options.SwaggerEndpoint("/swagger/farmer/swagger.json", "کشاورز");
                options.SwaggerEndpoint("/swagger/expert/swagger.json", "کارشناس");
                options.SwaggerEndpoint("/swagger/admin/swagger.json", "ادمین");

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
                // فقط گروه‌هایی که در «این سند» endpoint دارند — با ترتیب ثابت
                var used = new HashSet<string>();
                foreach (var path in document.Paths.Values)
                {
                    if (path.Operations is null)
                        continue;

                    foreach (var operation in path.Operations.Values)
                    {
                        if (operation.Tags is null)
                            continue;

                        foreach (var tag in operation.Tags)
                            used.Add(tag.Name);
                    }
                }

                var order = new Dictionary<string, int>();
                for (var i = 0; i < TagDescriptions.Length; i++)
                    order[TagDescriptions[i].Name] = i;

                document.Tags = used
                    .OrderBy(name => order.TryGetValue(name, out var index) ? index : int.MaxValue)
                    .Select(name => new OpenApiTag
                    {
                        Name = name,
                        Description = TagDescriptions.FirstOrDefault(t => t.Name == name).Description
                    })
                    .ToList();
            }
        }
    }
}
