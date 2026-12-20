# فیچر: فرم درخواست نهاده (Supply Request)

پیاده‌سازی بک‌اند فرم «درخواست نهاده — سطح ۱» مطابق فیگما (Fartak Design، فریم `131:2`).

## شاخه
`feature/supply-requests`

## جریان فرم

- **بخش ۱ اطلاعات کشاورزی**: فقط‌خواندنی، از `GET /api/farmers/me/summary` پیش‌پر می‌شود.
- **بخش ۲ مشخصات زمین و کشت**: مساحت کل، سطح زیر کشت گندم، مالکیت زمین، رقم گندم، نشانی دقیق زمین.
- **بخش ۳ وضعیت منابع زمین**: وضعیت آزمون خاک، منبع آب، کیفیت دسترسی به آب، روش آبیاری.
- **بخش ۴ نیازها (چندانتخابی از ۸ گزینه)** + توضیحات تکمیلی.
- دکمه‌ها: «ذخیره پیش‌نویس» (`isDraft=true`) و «ثبت درخواست و ادامه» (`isDraft=false` یا submit جداگانه).

## Endpoints

| متد | مسیر | توضیح |
|---|---|---|
| GET | `/api/farmers/me/summary` | پیش‌پرکردن بخش ۱ |
| GET | `/api/lookups?domain={...}` | کامبوها: land_ownership / soil_test_status / water_source / water_access / irrigation_type / supply_need_type |
| GET | `/api/catalog/varieties?cropCode=wheat` | کامبو «رقم گندم» |
| POST | `/api/supply-requests` | ثبت فرم (پیش‌نویس یا ثبت نهایی با `isDraft`) |
| PUT | `/api/supply-requests/{id}/draft` | به‌روزرسانی پیش‌نویس / ذخیرهٔ خودکار |
| POST | `/api/supply-requests/{id}/submit` | ثبت نهایی پیش‌نویس |
| POST | `/api/supply-requests/{id}/cancel` | لغو درخواست |
| GET | `/api/supply-requests/my` | فهرست درخواست‌های من (صفحه‌بندی) |
| GET | `/api/supply-requests/{id}` | جزئیات درخواست |

همهٔ مسیرهای supply-requests فقط با نقش Farmer (`[Authorize(Roles = "Farmer")]`) و مالکیت در Handler چک می‌شود.

## قدم‌های اجرا

```bash
git fetch origin feature/supply-requests
git checkout feature/supply-requests

# مایگریشن جدول‌های supply_requests و supply_request_needs
dotnet ef migrations add AddSupplyRequests \
  --project src/Infrastructure/Fartak.Infrastructure.SqlServer \
  --startup-project src/API/Fartak.API

dotnet ef database update \
  --project src/Infrastructure/Fartak.Infrastructure.SqlServer \
  --startup-project src/API/Fartak.API
```

سپس اسکریپت `docs/sql/seed-supply-request-lookups.sql` را در SSMS روی `FartakDb` اجرا کنید
(شناسه‌های فهرست‌ها ثابت هستند: 10101..10106 وضعیت‌ها، 10201.. مالکیت، 10301.. خاک،
10401.. منبع آب، 10501.. کیفیت دسترسی، 10601.. آبیاری، 10701.. نیازها).

## نکات طراحی

- وضعیت با lookup نگه داشته می‌شود (`supply_request_status`) — الگوی ProcurementBatch؛ گذارها در Application با کد وضعیت چک می‌شوند.
- پس از Submit، رکورد فقط‌خواندنی است (فقط Cancel)؛ ویرایش پس از ثبت خطای `SupplyRequest.AlreadySubmitted` می‌دهد.
- Submit فقط وقتی مجاز است که مساحت‌ها > 0، حداقل یک نیاز انتخاب شده باشد و نشانی + همهٔ کامبوهای بخش ۲/۳ پر شده باشند.
- کد رهگیری: `SR-{snowflake}` — یکتا با ایندکس unique.
- سطح زیر کشت گندم > مساحت کل با check constraint در دیتابیس هم بسته شده است.
- اعتبارسنجی فرم‌ها در دامنه انجام می‌شود؛ Validators فقط طول/عدد بودن را چک می‌کنند.
