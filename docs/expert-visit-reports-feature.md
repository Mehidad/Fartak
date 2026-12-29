# جریان بازدید مزرعهٔ کارشناس (Phase: Visit Reports)

پیاده‌سازی سند `BACKEND_API.md` پنل کارشناس — سه سرویس ضروری/پیشنهادی برای صفحهٔ «بازدید مزرعه»
و کارت «بازدید بعدی» داشبورد پنل کارشناس، به‌علاوهٔ آپلود عکس و سرو کردن فایل.

> **وضعیت:** کد کامل + seed SQL در ریپو است. migration طبق روال پروژه روی دستگاه توسعه تولید می‌شود (گام ۲).

---

## ۱) endpointهای تازه

| # | متد | مسیر | نقش | توضیح |
|---|---|---|---|---|
| ۱ | `GET` | `/api/experts/me/requests/{id}` | Expert | جزئیات کامل پرونده (ضروری) |
| ۲ | `POST` | `/api/experts/me/requests/{id}/visits` | Expert | ثبت گزارش بازدید (ضروری — هستهٔ جریان) |
| ۳ | `POST` | `/api/uploads/photos` | هر کاربر لاگین‌شده | آپلود عکس multipart (پیشنهادی) |
| ۴ | `PATCH` | `/api/experts/me/requests/{id}/visit-schedule` | Expert | تغییر زمان بازدید پیش‌رو (پیشنهادی) |
| — | `GET` | `/api/files/{attachmentId}` | هر کاربر لاگین‌شده | خواندن فایل پیوست (آدرس عمومی عکس‌ها) |
| — | — | آیتم لیست `GET /api/experts/me/requests` | Expert | فیلد تازهٔ `nextVisitAtUtc` اضافه شد |

### ۱-۱) GET `/api/experts/me/requests/{id}` — جزئیات کامل

همهٔ فیلدهای آیتم لیست + فیلدهای تازهٔ سند. اگر پروندهٔ جاری متعلق به کارشناس نباشد یا وجود نداشته باشد → **404** با بدنهٔ `{ code: "SupplyRequest.NotFound", message }`.

```json
{
  "id": "123...",
  "trackingCode": "SR-123...",
  "statusLookupId": "10103",
  "statusCode": "assigned",
  "statusTitle": "تخصیص‌یافته به کارشناس",
  "farmerFullName": "علی محمدی",
  "farmerMobile": "09121234567",
  "totalAreaHectares": 12.5,
  "wheatAreaHectares": 8,
  "landAddress": "روستای ...، قطعه ۱۲",
  "needTitles": ["سم و کود"],
  "createdAtUtc": "2026-12-01T08:30:00Z",
  "assignedAtUtc": "2026-12-02T10:00:00Z",
  "nextVisitAtUtc": null,
  "farmerNationalId": "0012345678",
  "farmTitle": "مزرعهٔ شمالی",
  "cropTitle": "گندم آبی",
  "plantedAtUtc": null,
  "latitude": 35.7,
  "longitude": 51.4,
  "photoUrls": [],
  "visits": [
    {
      "id": "456...",
      "visitKind": "in_person",
      "growthStageCode": "tillering",
      "growthStageTitle": "پنجه‌زنی",
      "statusNotes": "وضعیت کلی مزرعه مناسب است",
      "visitNeedKeys": ["pest_status", "irrigation_status"],
      "reviewNotes": "آفت نیامده، آبیاری منظم",
      "checklistItems": [
        { "key": "seed_condition", "checked": true, "condition": "good" },
        { "key": "pests", "checked": true, "condition": null }
      ],
      "checklistNotes": null,
      "scheduledAtUtc": "2026-12-25T09:00:00Z",
      "visitedAtUtc": "2026-12-20T11:15:00Z",
      "photoUrls": ["/api/files/789..."]
    }
  ]
}
```

نکتهٔ نگاشت:
- `farmerNationalId` از `farmer_profiles.national_id` خوانده می‌شود (اگر کشاورز پر نکرده باشد null است).
- `cropTitle` = عنوان رقم (`varieties.title`) اگر در فرم کشاورز انتخاب شده باشد.
- `farmTitle` و `plantedAtUtc` ستون‌های تازهٔ `supply_requests` هستند؛ فرم کشاورز از حالا این دو فیلد اختیاری را می‌پذیرد (`farmTitle`، `plantedAtUtc` در بدنهٔ Create/UpdateDraft) و تا آن موقع null برمی‌گردد.
- `photoUrls` بالای پاسخ = عکس‌های خود پرونده (`entity_type=supply_request`)؛ `photoUrls` داخل هر `visits[i]` = عکس‌های همان بازدید.
- فیلد `visits` اضافهٔ سند است (additive) — فرانت می‌تواند تاریخچهٔ بازدیدها را همان‌جا بکشد یا نادیده بگیرد.

### ۱-۲) POST `/api/experts/me/requests/{id}/visits` — ثبت گزارش بازدید

بدنه دقیقاً مطابق سند (camelCase):

```json
{
  "growthStageCode": "germination",
  "growthStageTitle": "جوانه‌زنی",
  "statusNotes": "وضعیت کلی مزرعه مناسب است",
  "scheduledAtUtc": "2026-12-25T09:00:00Z",
  "visitKind": "in_person",
  "visitNeedKeys": ["germination_check", "photos"],
  "reviewNotes": "خاک مرطوب و یکنواخت",
  "checklistItems": [
    { "key": "seed_condition", "checked": true, "condition": "good" },
    { "key": "pests", "checked": true, "condition": "bad" },
    { "key": "uniformity", "checked": true, "condition": "medium" },
    { "key": "weeds", "checked": false, "condition": null },
    { "key": "equipment", "checked": false, "condition": null }
  ],
  "checklistNotes": "آفت در قطعهٔ شمالی دیده شد",
  "photos": [
    { "fileName": "field-1.jpg", "contentType": "image/jpeg", "dataBase64": "..." }
  ]
}
```

رفتار بک‌اند:
- بررسی مالکیت: اگر پرونده متعلق به کارشناس جاری نباشد → **404**.
- اعتبارسنجی‌ها: `scheduledAtUtc` نباید در گذشته باشد؛ برای هر کلید چک‌لیست فقط یک آیتم؛ `visitKind` یکی از `in_person | phone`؛ حداکثر ۵ عکس، هر عکس حداکثر ۳ مگابایت (jpg/jpeg/png/webp).
- رکورد Visit با همهٔ فیلدها در جدول `supply_request_visits` + چک‌لیست‌ها در `supply_request_visit_checklist_items` ذخیره می‌شود.
- عکس‌های base64 در استوریج (پوشهٔ `uploads/...`) ذخیره و به‌صورت پیوست با `entity_type=supply_request_visit` به رکورد وصل می‌شوند.
- عکس‌های قبلاً بارگذاری‌شده هم پذیرفته می‌شوند: به‌جای `dataBase64` فیلد `url` (مثل `"/api/files/789...")` بفرستید — پیوست به همین بازدید پیوند می‌خورد.
- `statusCode` پرونده به `reporting` (تکمیل گزارش) می‌رود و `nextVisitAtUtc` پرونده = `scheduledAtUtc` ست می‌شود.
- اعلان درون‌برنامه‌ای «زمان بازدید ثبت شد» به کشاورز ارسال می‌شود (کد `expert_visit_scheduled`).

پاسخ موفق مطابق سند:

```json
{
  "id": "456...",
  "requestId": "123...",
  "statusCode": "reporting",
  "statusTitle": "تکمیل گزارش",
  "nextVisitAtUtc": "2026-12-25T09:00:00Z",
  "submittedAtUtc": "2026-12-20T11:15:00Z"
}
```

### ۱-۳) POST `/api/uploads/photos` — آپلود عکس

- `multipart/form-data` با فیلد `file` (jpg/jpeg/png/webp، حداکثر ۵ مگابایت).
- پاسخ: `{ "id": "789...", "url": "/api/files/789..." }`.
- فرانت می‌تواند همین `url` را داخل `photos[].url` ثبت گزارش بازدید بفرستد (بدون base64).

### ۱-۴) PATCH `/api/experts/me/requests/{id}/visit-schedule` — تغییر زمان بازدید

- بدنه: `{ "scheduledAtUtc": "2026-12-27T10:00:00Z" }` — باید آینده باشد.
- فقط زمان جابه‌جا می‌شود: `next_visit_at_utc` پرونده و زمان آخرین گزارش بازدید ثبت‌شده هم‌گام می‌شود.
- اگر وضعیت پرونده هنوز `assigned` باشد، به `visit_scheduled` می‌رود؛ اعلان «تغییر زمان بازدید» (کد `expert_visit_rescheduled`) به کشاورز می‌رود.
- پاسخ: `{ "requestId", "nextVisitAtUtc", "statusCode", "statusTitle" }`.

### ۱-۵) فیلد `nextVisitAtUtc` در آیتم لیست

به `GET /api/experts/me/requests` اضافه شد — کارت «بازدید بعدی» داشبورد بدون درخواست اضافه.

---

## ۲) تغییرات دیتابیس (migration)

migration در ریپو check-in نشده است — طبق روال پروژه، روی دستگاه توسعه تولید می‌شود.
تغییرات اسکیمای این فاز **non-breaking** است (ستون‌های nullable + دو جدول تازه):

```
supply_requests:      + farm_title nvarchar(120) null، planted_at datetime2 null،
                        next_visit_at_utc datetime2 null
supply_request_visits (جدول تازه):
  id bigint PK، supply_request_id FK→supply_requests CASCADE، expert_id FK→users RESTRICT،
  visited_at_utc، scheduled_at_utc، visit_kind nvarchar(20)، growth_stage_code nvarchar(50)،
  growth_stage_title nvarchar(120)، status_notes nvarchar(1000)، visit_need_keys nvarchar(500) (JSON)،
  review_notes nvarchar(2000)، checklist_notes nvarchar(2000)، created_at
supply_request_visit_checklist_items (جدول تازه):
  id bigint PK، supply_request_visit_id FK→supply_request_visits CASCADE،
  item_key nvarchar(50)، checked bit، condition_code nvarchar(20)
  unique (supply_request_visit_id, item_key)
```

**گام ۱ — اجرای seed:**
`docs/sql/seed-expert-visit-lookups.sql` را در SSMS اجرا کنید (وضعیت‌های visit_scheduled/in_visit/reporting + دو نوع اعلان تازه).

**گام ۲ — تولید و اعمال migration:**

```bash
dotnet ef migrations add ExpertVisitReports \
  --project src/Infrastructure/Fartak.Infrastructure.SqlServer \
  --startup-project src/API/Fartak.API
dotnet ef database update \
  --project src/Infrastructure/Fartak.Infrastructure.SqlServer \
  --startup-project src/API/Fartak.API
```

> توجه: اگر migration فاز مچ‌کردن کارشناس (region/assignment) هنوز روی دیتابیس اعمال نشده،
> اولین migration تازه شامل آن تغییرات هم می‌شود — طبیعی است و یک‌جا اعمال می‌شود.

---

## ۳) معماری (DDD + CQRS)

```
Domain (Fartak.Domain/SupplyRequest):
  SupplyRequest (تجمع)
    + NextVisitAtUtc / FarmTitle / PlantedAt + _visits
    + RecordVisitReport(...) — ثبت گزارش + گذار وضعیت به reporting
    + RescheduleVisit(newTime, newStatusId?) — تغییر زمان (PATCH)
    SupplyRequestVisit (فرزند) + SupplyRequestVisitChecklistItem (فرزندِ فرزند)
  Attachment + LinkToEntity(...) — پیوند پیوستِ upload به موجودیت نهایی (فایل write-once می‌ماند)

Application (Fartak.Application):
  Queries/GetExpertSupplyRequestDetail     — GET جزئیات (۴۰۴ برای پروندهٔ دیگران)
  Commands/RecordExpertVisitReport         — POST گزارش بازدید (عکس base64/url + اعلان کشاورز)
  Commands/RescheduleExpertVisit           — PATCH تغییر زمان + اعلان کشاورز
  Files/Commands/UploadPhoto، Files/Queries/GetFileContent
  Contract/IFileStorage                    — قرارداد استوریج
  SupplyRequestStatusLookup                — کدهای تازهٔ وضعیت
  SystemLookup                             — کدهای تازهٔ اعلان

Infrastructure (Fartak.Infrastructure.SqlServer):
  Storage/LocalFileStorage                 — دیسک محلی (ریشه: FileStorage:Root در appsettings)
  SupplyRequestVisitConfiguration (+ChecklistItem) + به‌روزرسانی SupplyRequestConfiguration
  SupplyRequestRepository.GetByIdAsync     — Include Visits → ChecklistItems

API (Fartak.API/Controllers):
  ExpertsController  — GET detail / POST visits / PATCH visit-schedule
  UploadsController  — POST photos
  FilesController    — GET files/{id}
  CORS               — پورت 5173 (پنل کارشناس) هم اضافه شد
```

ذخیرهٔ عکس فعلاً روی دیسک محلی است (`uploads/{yyyy}/{MM}/{guid}.jpg` کنار پروژهٔ API)؛
برای انتقال به S3/MinIO فقط `LocalFileStorage` عوض می‌شود — بقیهٔ کد دست‌نخورده می‌ماند.

---

## ۴) چک‌لیست تست دستی

1. seed اجرا شود + migration اعمال شود + `dotnet build` موفق.
2. کارشناس با نقش Expert لاگین کند → `GET /api/experts/me/requests` → آیتم‌ها `nextVisitAtUtc: null` دارند.
3. `GET /api/experts/me/requests/{id}` برای پروندهٔ خودش → ۲۰۰ با فیلدهای تازه؛ برای پروندهٔ کارشناس دیگر → **404**.
4. `POST /api/uploads/photos` با یک فایل jpg → `{ id, url }`.
5. `POST /visits` با عکس base64 + چک‌لیست کامل → پاسخ `statusCode=reporting`؛ در DB: ردیف بازدید + چک‌لیست + پیوست‌ها؛ پرونده `next_visit_at_utc` گرفت و اعلان برای کشاورز ثبت شد.
6. همان فراخوانی با `scheduledAtUtc` گذشته → 400 با کد `SupplyRequest.VisitScheduledInPast`.
7. `PATCH visit-schedule` با زمان آینده → پاسخ 200؛ اعلان «تغییر زمان بازدید» برای کشاورز.
8. `GET /api/files/{id}` با توکن → محتوای عکس برگردانده می‌شود.
