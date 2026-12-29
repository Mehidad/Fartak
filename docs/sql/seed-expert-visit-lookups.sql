-- ============================================================
-- Seed فهرست‌های جریان بازدید مزرعهٔ کارشناس (جدول lookups)
-- اجرا در SSMS روی دیتابیس FartakDb — اجرای مجدد امن است (idempotent)
-- دامنه‌ها: supply_request_status (سه کد تازهٔ چرخهٔ بازدید)، notification_type (دو کد تازه)
-- سند مرجع: docs/expert-visit-reports-feature.md
-- ============================================================

SET NOCOUNT ON;

DECLARE @rows TABLE (
    id bigint,
    domain nvarchar(50),
    code nvarchar(50),
    title nvarchar(120),
    sort_order int
);

-- وضعیت‌های تازهٔ چرخهٔ حیات درخواست نهاده — گام‌های پنل کارشناس:
--   assigned (نیازمند بررسی) → visit_scheduled (بازدید پیش رو) → in_visit (در حال بازدید) → reporting (تکمیل گزارش)
INSERT INTO @rows VALUES
(10108, 'supply_request_status', 'visit_scheduled', N'بازدید پیش رو',  8),
(10109, 'supply_request_status', 'in_visit',         N'در حال بازدید', 9),
(10110, 'supply_request_status', 'reporting',        N'تکمیل گزارش',   10);

-- انواع اعلان تازهٔ جریان بازدید (به کشاورز)
INSERT INTO @rows VALUES
(10903, 'notification_type', 'expert_visit_scheduled',  N'ثبت زمان بازدید',    3),
(10904, 'notification_type', 'expert_visit_rescheduled', N'تغییر زمان بازدید', 4);

INSERT INTO lookups (id, domain, code, title, sort_order, is_active, meta)
SELECT r.id, r.domain, r.code, r.title, r.sort_order, 1, NULL
FROM @rows r
WHERE NOT EXISTS (
    SELECT 1 FROM lookups l WHERE l.domain = r.domain AND l.code = r.code
);

PRINT 'expert-visit lookups seeded.';
