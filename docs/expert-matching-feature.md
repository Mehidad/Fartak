# مچ‌کردن و تخصیص کارشناس به درخواست نهاده (Expert Matching)

جریان: کشاورز فرم را ثبت می‌کند (Submit) → سیستم بهترین کارشناس را بر اساس امتیاز مچ انتخاب می‌کند →
وضعیت درخواست به «assigned» می‌رود → اعلان درون‌برنامه‌ای برای همهٔ ادمین‌ها + اعلان و پیامک برای کارشناس →
اگر کارشناس مناسبی نبود، ادمین اعلان «نیاز به تخصیص دستی» می‌گیرد و می‌تواند از پنل، کارشناس را دستی انتخاب کند.

## ۱) امتیاز مچ (۰ تا ۱۰۰)

| فاکتور | وزن | منطق |
|---|---|---|
| تخصص مشترک | ۶۰ | نسبت تخصص‌های مشترکِ «درخواست» و «کارشناس» به تعداد تخصص‌های درخواست (مهم‌ترین فاکتور) |
| امتیاز عملکرد کارشناس | ۲۰ | `expert_profiles.score` از ۰ تا ۱۰۰ — در شروع کار همه ۵۰ هستند؛ بعداً از KPI واقعی (عملکرد پیش‌بینی‌شده در برابر نهایی + امتیاز کشاورز) پر می‌شود |
| فاصلهٔ کارشناس تا مزرعه | ۲۰ | تا ۲۵ کیلومتر امتیاز کامل؛ خطی تا ۲۰۰ کیلومتر صفر؛ بدون لوکیشن (کارشناس یا مزرعه) = امتیاز خنثی ۰٫۵ |

کاندیدها فقط کارشناسان **فعال** با **ظرفیت آزاد** هستند
(پرونده‌های فعال = درخواست‌های تخصیص‌یافتهٔ لغونشده؛ سقف = `max_active_cases`).

وزن‌ها ثابت کد هستند (`ExpertMatchingService.Weight*`) و بعداً با دادهٔ واقعی قابل تغییرند.

## ۲) تغییرات دیتابیس (migration)

migration در ریپو check-in نشده است — طبق روال پروژه، روی دستگاه توسعه تولید می‌شود.
(دلیل: فایل‌های Designer/Snapshot حجیم‌اند و EF باید همان‌جا یکدست تولیدشان کند.)

**گام ۱ — پیش‌نیاز امنیتی (در SSMS روی FartakDb):**
EF هنگام ساخت migration، ستون `region_id` حذف‌شده را با ستون تازهٔ `assignment_source_id`
(هر دو bigint nullable) «rename» می‌کند؛ اگر ردیف‌های قدیمی region داشته باشند، FK جدید به
lookups می‌شکند. با NULL کردن مقادیر قدیمی، rename کاملاً بی‌خطر می‌شود و وضعیت نهایی schema
دقیقاً برابر drop/add است (دادهٔ منطقه پس از طراحی جدید وظیفهٔ قبل، در farmer_profiles زندگی می‌کند):

```sql
IF COL_LENGTH('supply_requests', 'region_id') IS NOT NULL
    UPDATE supply_requests SET region_id = NULL;
```

فایل آماده: `docs/sql/pre-migration-null-region.sql`

**گام ۲ — تولید و اعمال migration:**

```bash
dotnet ef migrations add ExpertMatchingAndRemoveIdentity \
  --project src/Infrastructure/Fartak.Infrastructure.SqlServer \
  --startup-project src/API/Fartak.API

dotnet ef database update \
  --project src/Infrastructure/Fartak.Infrastructure.SqlServer \
  --startup-project src/API/Fartak.API
```

`Up()` شامل این موارد است:

**جدول supply_requests:**
- حذف ستون‌ها/کلیدها: `farmer_full_name`, `national_id`, `mobile`, `region_id` (+ FK/index منطقه)
- ستون‌های جدید: `latitude` decimal(9,6)، `longitude` decimal(9,6)، `assigned_expert_id`، `assigned_at`،
  `assignment_source_id`، `assignment_score` decimal(5,2)، `assignment_note` nvarchar(500)
- جدول جدید: `supply_request_specializations` (supply_request_id, lookup_id) — FK به درخواست و lookups

**جدول expert_profiles:**
- ستون‌های جدید: `score` decimal(5,2) NOT NULL با DEFAULT 50، `base_latitude` decimal(9,6)، `base_longitude` decimal(9,6)

**جدول جدید:**
- `expert_specializations` (expert_user_id, lookup_id) — FK به users و lookups

سپس seed فهرست‌ها در SSMS اجرا شود:

```sql
-- فایل: docs/sql/seed-expert-matching-lookups.sql
```

این seed شامل: وضعیت `assigned` (۱۰۱۰۷)، `assignment_source` (auto/manual)، `notification_type`
(دو کد)، و ۱۰ تخصص نمونهٔ `expert_specialization` است — idempotent است.

## ۳) تغییرات API

### کشاورز (موجود — فقط فیلدهای جدید)

- `GET /api/lookups?domain=expert_specialization` → چیپ‌های «تخصص موردنیاز» فرم
- `POST /api/supply-requests` و `PUT /api/supply-requests/{id}/draft` → دو فیلد جدید:
  ```json
  { "specializationLookupIds": [11001, 11004], "latitude": 34.6416, "longitude": 62.2078 }
  ```
  حداکثر ۵ تخصص؛ latitude/longitude اختیاری است اما اگر ثبت شود هر دو مختصه لازم است.
- **ثبت نهایی بدون انتخاب تخصص خطا می‌دهد** (`SupplyRequest.EmptySpecializations`) — فرم باید بخش «تخصص موردنیاز» را داشته باشد.
- خروجی Submit و Create حالا `assignedExpertUserId` هم برمی‌گرداند (تهی یعنی فعلاً کارشناسی تخصیص نیافت — ادمین دستی اقدام می‌کند).
- `GET /api/supply-requests/{id}` → فیلدهای جدید: `specializations[]`، `latitude`، `longitude`،
  `assignedExpertUserId`، `assignedExpertFullName`، `assignedAtUtc`، `assignmentScore`،
  `assignmentSourceCode/Title`، `assignmentNote` — ساختار قبلی حفظ شده (فقط add).

### کارشناس

- `GET /api/experts/me/requests` → «پرونده‌های من» (شامل نام/موبایل کشاورز، مساحت‌ها، نشانی، نیازها)

### ادمین

- `GET /api/admin/supply-requests?statusCode=submitted&pageNumber=1&pageSize=20`
  → فهرست همهٔ درخواست‌ها با نام کشاورز/کارشناس، امتیاز مچ و منبع تخصیص
  (`statusCode=submitted` یعنی منتظر تخصیص دستی)
- `GET /api/admin/supply-requests/{id}/expert-candidates`
  → کاندیدهای رتبه‌بندی‌شده با تفکیک فاکتورها (specializationScore/performanceScore/distanceScore/distanceKm/activeCases)
- `POST /api/admin/supply-requests/{id}/assign-expert` بدنه `{ "expertUserId": 123, "note": "..." }`
  → تخصیص دستی یا تغییر کارشناس فعلی (چک فعال‌بودن و ظرفیت انجام می‌شود؛ اعلان + پیامک ارسال می‌شود)
- `GET /api/admin/users?search=ریاضی&roleId=` → جستجوی کاربران بر اساس بخشی از نام یا موبایل + فیلتر اختیاری نقش
  → خروجی: `{ totalCount, pageNumber, pageSize, items: [{ userId, fullName, mobile, roleId, roleName, hasExpertProfile, createdAtUtc }] }`
  (گام اول «تعریف کارشناس»: یافتن کاربرِ ثبت‌نام‌شده پیش از تخصیص نقش)
- `GET /api/admin/experts` → فهرست کارشناس‌ها با تخصص‌ها/امتیاز/ظرفیت/پرونده‌های فعال
- `GET /api/admin/experts/{userId}` → جزئیات یک کارشناس برای پیش‌پر کردن فرم ویرایش
  (خطا اگر کاربر نباشد یا نقش `Expert` نداشته باشد)
- `PUT /api/admin/experts/{userId}` → ثبت/ویرایش کارشناس (upsert) — بدنه:
  ```json
  {
    "specialty": "کارشناس فنی کشت گندم",
    "specializationLookupIds": [11001, 11002],
    "latitude": 34.64, "longitude": 62.20,
    "score": 55, "maxActiveCases": 12, "maxDailyVisits": 2, "isActive": true
  }
  ```
  هر فیلد تهی یعنی «بدون تغییر»؛ `specializationLookupIds: []` یعنی پاک‌کردن همهٔ تخصص‌ها.
  کاربر باید از قبل نقش `Expert` داشته باشد — `PUT /api/users/{id}/role` با بدنه `{ "roleId": 2 }`
  (شناسهٔ نقش‌ها: Farmer=1، Expert=2، Mentor=3، Admin=4) — سپس این endpoint پروفایل را می‌سازد (upsert).

**جریان کامل «تعریف کارشناس» در پنل ادمین:**
1. کارشناس با OTP ثبت‌نام می‌کند (مثل کشاورز)
2. `GET /api/admin/users?search=موبایل‌یا‌نام` → یافتن کاربر
3. `PUT /api/users/{id}/role` با `{ "roleId": 2 }` → دادن نقش Expert (اجازهٔ فعالیت در سیستم)
4. `PUT /api/admin/experts/{userId}` با تخصص‌ها/مکان/ظرفیت و `isActive: true` → پروفایل کارشناس
5. از این پس هر Submit کشاورز با تخصص مشترک می‌تواند به او مچ شود؛ او پرونده را در `GET /api/experts/me/requests` و اعلانش در `GET /api/notifications/my` می‌بیند

### اعلان‌ها

- `GET /api/notifications/my` → اعلان‌های کاربر جاری (ادمین/کارشناس/کشاورز)
  انواع: `supply_request_assigned`، `supply_request_manual_review`

## ۴) فرایند پیامک

پیام‌ها فعلاً با `ISmsSender` (پیاده‌سازی `SmsSender` در Infrastructure) فقط **لاگ می‌شوند**؛
وقتی سرویس پیامک (کاوه‌نگار/…) انتخاب شد، فقط همین کلاس به‌روز می‌شود و بقیهٔ کد دست‌نخورده می‌ماند.
متن پیامک کارشناس: «فرتاک: درخواست نهاده با کد رهگیری {code} به شما تخصیص یافت. لطفاً وارد پنل کارشناس شوید.»

## ۵) تست دستی پیشنهادی

1. seed اجرا شود + migration بالا زده شود + build موفق
2. یک کاربر با نقش `Expert` بسازید و `PUT /api/admin/experts/{userId}` با تخصص‌ها ثبت کنید
3. کشاورز وارد شود → فرم کامل با `specializationLookupIds` → Submit
4. بررسی: خروجی Submit `assignedExpertUserId` دارد؛ `GET /api/admin/supply-requests?statusCode=assigned` ردیف را با امتیاز مچ نشان می‌دهد؛ `GET /api/experts/me/requests` برای کارشناس پرونده را نشان می‌دهد؛ `GET /api/notifications/my` برای ادمین و کارشناس اعلان دارد؛ لاگ پیامک در کنسول
5. یک مورد بدون کاندید: همهٔ کارشناس‌ها را غیرفعال کنید → Submit → وضعیت می‌ماند `submitted` و ادمین اعلان «تخصیص دستی» می‌گیرد → تخصیص با `POST assign-expert`

## ۶) گام‌های بعدی (بدون تغییر در این فاز)

- پذیرش/رد پرونده توسط کارشناس + ثبت بازدید مزرعه (FieldVisit) روی پرونده
- محاسبهٔ خودکار `score` کارشناس از KPI (نتیجهٔ پیش‌بینی در برابر عملکرد نهایی + امتیاز کشاورز)
- CRUD اعلان‌ها (MarkRead) و اتصال SignalR برای اعلان زندهٔ ادمین
