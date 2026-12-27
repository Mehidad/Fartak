# قابلیت «ثبت زمان بازدید + اعلان و تأیید کشاورز/ایجنت» — قرارداد بک‌اند

این سند قرارداد کامل قابلیت ثبت زمان بازدید کارشناس و جریان تأیید آن از سوی کشاورز و ایجنت کشاورز است.
سمت فرانت‌اند (پنل کارشناس — مخزن `Fartak_Expert`) بر همین قرارداد پیاده شده است؛ تا زمان آماده‌شدن endpointها، فرانت‌اند ثبت را به‌صورت محلی نگه می‌دارد و با `backendReady: false` صریحاً اعلام می‌کند.

## ۱. جریان کلی (مطابق فیگما)

1. کارشناس پرونده را باز می‌کند و وارد جریان «ثبت بازدید» می‌شود.
2. فاز ۱ — **ثبت وضعیت → زمان بازدید → بررسی و تأیید**: کارشناس زمان بازدید را ثبت می‌کند و یک «توضیح مختصر» (`farmerNotice`) برای کشاورز و ایجنت کشاورز می‌نویسد (قالب پیش‌فرض خودکار دارد).
3. با ثبت زمان، بک‌اند باید:
   - رکورد بازدید را با وضعیت «در انتظار تأیید» بسازد (upsert برای بازدیدِ بدونِ گزارشِ همان پرونده).
   - برای **کشاورز** و **ایجنت کشاورز** اعلان (و پیامک) با همان متن توضیح بفرستد.
4. کشاورز/ایجنت زمان را بررسی می‌کنند و یکی از دو پاسخ را می‌دهند:
   - **تأیید زمان** (`approved`)
   - **درخواست تغییر زمان** (`change_requested`) — اختیاری با پیشنهاد زمان جدید و توضیح.
5. پاسخ آن‌ها باید به‌صورت اعلان برای **کارشناس** بیاید و در جزئیات همان پرونده (`farmerApprovalStatus` و فیلدهای همراه) بازتاب داده شود تا داشبورد کارشناس چیپ وضعیت را نشان دهد.
6. فاز ۲ — پس از بازدید حضوری مزرعه، کارشناس همان endpoint را با چک‌لیست کامل و عکس‌ها دوباره صدا می‌زند (گزارش نهایی).

## ۲. مدل داده پیشنهادی — FieldVisit

| فیلد | نوع | توضیح |
| --- | --- | --- |
| `Id` | `long` (اسنوفلِیک، سریالایز به رشته) | شناسه بازدید |
| `SupplyRequestId` | `long` | FK به پرونده — یکتا در میان بازدیدهای بدونِ گزارش (upsert) |
| `ExpertUserId` | `long` | کارشناس ثبت‌کننده |
| `GrowthStageCode` / `GrowthStageTitle` | `string?` | مرحله رشد (code + title، تا lookup بک‌اند وصل شود) |
| `StatusNotes` | `string?` | یادداشت وضعیت مزرعه (فاز ۱) |
| `ScheduledAtUtc` | `DateTime?` | زمان بازدید (UTC؛ ورودی از تهران +03:30) |
| `VisitKind` | `string` | `in_person` یا `phone` |
| `VisitNeedKeys` | `List<string>` | موارد مورد نیاز در بازدید |
| `ReviewNotes` | `string?` | یادداشت بررسی کارشناس (فاز ۱) |
| `FarmerNotice` | `string?` | توضیح مختصر ارسالی به کشاورز و ایجنت |
| `ApprovalStatus` | `string` | `pending` / `approved` / `change_requested` (پیش‌فرض `pending`) |
| `ApprovalRespondedByUserId` | `long?` | کشاورز یا ایجنت پاسخ‌دهنده |
| `ApprovalRespondedAtUtc` | `DateTime?` | زمان پاسخ |
| `ProposedAtUtc` | `DateTime?` | پیشنهاد زمان جدید (در درخواست تغییر) |
| `ApprovalNote` | `string?` | توضیح پاسخ‌دهنده |
| `ChecklistItems` | JSON: `[{key, checked, condition}]` | گزارش میدانی (فاز ۲) |
| `ChecklistNotes` | `string?` | یادداشت چک‌لیست |
| `Photos` | JSON: `[{fileName, contentType, dataBase64}]` | تا آماده‌شدن endpoint آپلود، base64 داخل خود رکورد |
| `ReportCompleted` | `bool` | چک‌لیست کامل ثبت شده؟ |
| `CreatedAtUtc` / `SubmittedAtUtc` | `DateTime` | زمان‌بندی‌ها |

وضعیت خود پرونده (`SupplyRequest`):
- فاز ۱: `statusCode = visit_scheduled` و `nextVisitAtUtc = ScheduledAtUtc`.
- فاز ۲ (گزارش کامل): `statusCode = reporting`.

## ۳. Endpoint کارشناس — ثبت زمان‌بندی / گزارش

```
POST /api/experts/me/requests/{requestId}/visits
Authorization: Bearer {accessToken}   (نقش Expert)
```

بدنه (camelCase؛ همه فیلدهای اختیاری به‌جز زمان در فاز ۱):

```json
{
  "growthStageCode": "tillering",
  "growthStageTitle": "پنجه‌زنی",
  "statusNotes": "متن ثبت وضعیت",
  "scheduledAtUtc": "2026-12-30T05:30:00.000Z",
  "visitKind": "in_person",
  "visitNeedKeys": ["germination_check", "photos"],
  "reviewNotes": "یادداشت بررسی",
  "farmerNotice": "سعید معیری عزیز؛ کارشناس فرتاک برای بازدید مزرعهٔ شما زمان ... را ثبت کرد. ...",
  "checklistItems": [],
  "checklistNotes": null,
  "photos": []
}
```

- فاز ۱: `checklistItems` خالی، `checklistNotes` و `photos` تهی → ساخت/به‌روزرسانی رکورد زمان‌بندی.
- فاز ۲: همان مسیر با چک‌لیست کامل + عکس‌ها → `ReportCompleted = true`.

پاسخ موفق `200`:

```json
{
  "requestId": "15886888252979824384",
  "trackingCode": "FT-1403-0286",
  "statusCode": "visit_scheduled",
  "statusTitle": "بازدید پیش رو",
  "scheduledAtUtc": "2026-12-30T05:30:00.000Z",
  "farmerNotice": "سعید معیری عزیز؛ ...",
  "reportCompleted": false,
  "approvals": [
    { "role": "farmer", "roleTitle": "کشاورز", "status": "pending", "statusTitle": "در انتظار تأیید" },
    { "role": "agent", "roleTitle": "ایجنت کشاورز", "status": "pending", "statusTitle": "در انتظار تأیید" }
  ],
  "submittedAtUtc": "2026-12-27T10:00:00.000Z"
}
```

خطاها با الگوی موجود: `400 { code, message, details }`.

## ۴. اعلان‌ها و پیامک پس از ثبت زمان

با ثبت موفق فاز ۱، بک‌اند برای دو گیرنده رکورد اعلان می‌سازد (الگوی موجود `Notification` + `SmsSender`):

| گیرنده | `typeCode` | `title` | `body` |
| --- | --- | --- | --- |
| کشاورز | `visit_scheduled` | زمان‌بندی بازدید مزرعه | `farmerNotice` (توضیح مختصر کارشناس) + کد رهگیری |
| ایجنت کشاورز | `visit_scheduled` | زمان‌بندی بازدید مزرعه | همان متن + کد رهگیری |

- `relatedEntityType = "SupplyRequest"` و `relatedEntityId = رکورد پرونده`.
- گیرنده «ایجنت کشاورز»: کاربر با نقش Agent متصل به همان کشاورز/منطقه؛ اگر ایجنتی تعریف نشده بود، فقط کشاورز.
- پیامک: همان متن `farmerNotice` با شماره ثبت‌شدهٔ هر گیرنده (در صورت فعال‌بودن).

## ۵. Endpointهای پاسخ کشاورز/ایجنت (اپ کشاورز یا پنل بعدی)

```
GET  /api/farmers/me/requests/{requestId}/visit-approval   → وضعیت فعلی برای نمایش
POST /api/farmers/me/requests/{requestId}/visit-approval   → ثبت پاسخ
Authorization: Bearer {accessToken}   (نقش Farmer یا Agent)
```

بدنه POST:

```json
{ "decision": "approved" }
```

یا:

```json
{
  "decision": "change_requested",
  "proposedAtUtc": "2027-01-02T08:00:00.000Z",
  "note": "این روز در سفر هستم؛ پیشنهاد: دوشنبه صبح"
}
```

رفتار بک‌اند:
1. `ApprovalStatus` روی `approved` یا `change_requested` می‌رود و فیلدهای پاسخ پر می‌شوند.
2. اعلان برای **کارشناس** با `typeCode = visit_approved` یا `visit_change_requested` و `relatedEntityType = "SupplyRequest"`.
3. در درخواست تغییر، `ScheduledAtUtc` دست‌نخورده می‌ماند تا کارشناس زمان جدید را با همان `POST .../visits` (بدون `checklistItems`) ثبت کند؛ در آن ثبتِ جدید `ApprovalStatus` دوباره `pending` می‌شود.

## ۶. بازتاب در پاسخ‌های موجود

- آیتم لیست کارشناس (`GET /api/experts/me/requests`) و جزئیات پرونده (`GET /api/experts/me/requests/{id}` — نیازمندی در دست پیاده‌سازی): افزودن
  `farmerApprovalStatus`, `approvalRespondedAtUtc`, `proposedVisitAtUtc`, `approvalNote`.
  فرانت‌اند با وجود همین فیلدها چیپ «در انتظار تأیید کشاورز / تأیید شد / درخواست تغییر زمان» را در داشبورد و پرونده نشان می‌دهد؛ بدون آن‌ها چیزی نمایش داده نمی‌شود (بدون شکستگی).
- اعلان‌ها با همان `GET /api/notifications/my` موجود خوانده می‌شوند.

## ۷. ترتیب پیشنهادی پیاده‌سازی

1. Entity + EF configuration + migration (تولید با `dotnet ef` روی ماشین توسعه، مطابق روال repo).
2. Command/Handler ثبت بازدید (upsert) + endpoint کارشناس.
3. ساخت اعلان برای کشاورز/ایجنت + پیامک (`SmsSender` موجود).
4. Endpointهای پاسخ کشاورز/ایجنت + اعلان پاسخ برای کارشناس.
5. افزودن فیلدهای وضعیت تأیید به DTOهای لیست/جزئیات.
