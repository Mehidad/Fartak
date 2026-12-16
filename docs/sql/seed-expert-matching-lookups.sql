-- ============================================================
-- Seed فهرست‌های مچ‌کردن و تخصیص کارشناس (جدول lookups)
-- اجرا در SSMS روی دیتابیس FartakDb — اجرای مجدد امن است (idempotent)
-- دامنه‌ها: supply_request_status (کد جدید assigned)، assignment_source،
--           notification_type، expert_specialization
-- ============================================================

SET NOCOUNT ON;

DECLARE @rows TABLE (
    id bigint,
    domain nvarchar(50),
    code nvarchar(50),
    title nvarchar(120),
    sort_order int
);

-- وضعیت جدید چرخهٔ حیات درخواست نهاده: پس از تخصیص کارشناس
INSERT INTO @rows VALUES
(10107, 'supply_request_status', 'assigned', N'تخصیص‌یافته به کارشناس', 7);

-- منبع تخصیص (خودکار توسط سیستم / دستی توسط ادمین)
INSERT INTO @rows VALUES
(10801, 'assignment_source', 'auto',   N'تخصیص خودکار (مچ سیستم)', 1),
(10802, 'assignment_source', 'manual', N'تخصیص دستی (ادمین)',       2);

-- انواع اعلان سیستمی
INSERT INTO @rows VALUES
(10901, 'notification_type', 'supply_request_assigned',       N'تخصیص درخواست نهاده',   1),
(10902, 'notification_type', 'supply_request_manual_review',  N'نیاز به اقدام دستی ادمین', 2);

-- تخصص کارشناس‌ها (دامنهٔ مشترک تخصص کارشناس و «تخصص موردنیاز» فرم کشاورز)
-- ادمین هر وقت خواست می‌تواند ردیف جدید اضافه کند یا عنوان‌ها را با همین الگو تغییر دهد
INSERT INTO @rows VALUES
(11001, 'expert_specialization', 'pest_disease_control',    N'آفات و بیماری‌های گیاهی',        1),
(11002, 'expert_specialization', 'soil_fertilizer',         N'خاک و تغذیه (کود)',              2),
(11003, 'expert_specialization', 'irrigation_water',        N'آبیاری و منابع آب',              3),
(11004, 'expert_specialization', 'agronomy_cultivation',    N'زراعت و مدیریت کشت',             4),
(11005, 'expert_specialization', 'seed_variety',             N'بذر و رقم',                      5),
(11006, 'expert_specialization', 'machinery_mechanization', N'ماشین‌آلات و مکانیزاسیون',       6),
(11007, 'expert_specialization', 'agri_finance',            N'اقتصاد کشاورزی و تأمین مالی',    7),
(11008, 'expert_specialization', 'weed_control',            N'کنترل علف‌های هرز',              8),
(11009, 'expert_specialization', 'spraying_protection',     N'سم‌پاشی و گیاه‌پزشکی',            9),
(11010, 'expert_specialization', 'harvest_post_harvest',    N'برداشت و پس از برداشت',          10);

INSERT INTO lookups (id, domain, code, title, sort_order, is_active, meta)
SELECT r.id, r.domain, r.code, r.title, r.sort_order, 1, NULL
FROM @rows r
WHERE NOT EXISTS (
    SELECT 1 FROM lookups l WHERE l.domain = r.domain AND l.code = r.code
);

PRINT 'expert-matching lookups seeded.';
