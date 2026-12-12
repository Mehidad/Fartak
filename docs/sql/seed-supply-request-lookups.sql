-- ============================================================
-- Seed فهرست‌های فرم درخواست نهاده (جدول lookups)
-- اجرا در SSMS روی دیتابیس FartakDb — اجرای مجدد امن است (idempotent)
-- دامنه‌ها: supply_request_status، land_ownership، soil_test_status،
--           water_source، water_access، irrigation_type، supply_need_type
-- ============================================================

SET NOCOUNT ON;

DECLARE @rows TABLE (
    id bigint,
    domain nvarchar(50),
    code nvarchar(50),
    title nvarchar(120),
    sort_order int
);

-- وضعیت درخواست نهاده
INSERT INTO @rows VALUES
(10101, 'supply_request_status', 'draft',        N'پیش‌نویس',     1),
(10102, 'supply_request_status', 'submitted',    N'ثبت‌شده',      2),
(10103, 'supply_request_status', 'under_review', N'در حال بررسی', 3),
(10104, 'supply_request_status', 'approved',     N'تأیید شده',    4),
(10105, 'supply_request_status', 'rejected',     N'رد شده',       5),
(10106, 'supply_request_status', 'canceled',     N'لغو شده',      6);

-- مالکیت زمین (بخش ۲ فرم)
INSERT INTO @rows VALUES
(10201, 'land_ownership', 'owner',        N'مالک',          1),
(10202, 'land_ownership', 'tenant',       N'مستأجر',        2),
(10203, 'land_ownership', 'owner_tenant', N'مالک و مستأجر', 3);

-- وضعیت آزمون خاک (بخش ۳ فرم)
INSERT INTO @rows VALUES
(10301, 'soil_test_status', 'not_done',    N'انجام نشده',   1),
(10302, 'soil_test_status', 'done',        N'انجام شده',    2),
(10303, 'soil_test_status', 'in_progress', N'در حال انجام', 3);

-- منبع آب (بخش ۳ فرم)
INSERT INTO @rows VALUES
(10401, 'water_source', 'well',      N'چاه',               1),
(10402, 'water_source', 'river',     N'رودخانه',           2),
(10403, 'water_source', 'canal',     N'کانال و کانال‌کشی', 3),
(10404, 'water_source', 'rain',      N'باران',             4),
(10405, 'water_source', 'reservoir', N'مخزن و استخر',      5);

-- کیفیت دسترسی به آب (بخش ۳ فرم)
INSERT INTO @rows VALUES
(10501, 'water_access', 'poor',   N'ضعیف',  1),
(10502, 'water_access', 'medium', N'متوسط', 2),
(10503, 'water_access', 'good',   N'خوب',   3);

-- روش آبیاری (بخش ۳ فرم)
INSERT INTO @rows VALUES
(10601, 'irrigation_type', 'surface',   N'سطحی',    1),
(10602, 'irrigation_type', 'drip',      N'قطره‌ای', 2),
(10603, 'irrigation_type', 'sprinkler', N'بارانی',  3);

-- نیازهای فرم — بخش ۴ «چه کمکی از فراتک نیاز دارید؟»
INSERT INTO @rows VALUES
(10701, 'supply_need_type', 'certified_seed',            N'بذر گواهی‌شده',       1),
(10702, 'supply_need_type', 'base_topdress_fertilizer',  N'کود پایه و سرک',      2),
(10703, 'supply_need_type', 'pesticide_herbicide',       N'سم و علف‌کش',         3),
(10704, 'supply_need_type', 'water_supply_coordination', N'تأمین یا هماهنگی آب', 4),
(10705, 'supply_need_type', 'soil_test',                 N'آزمایش خاک',          5),
(10706, 'supply_need_type', 'planting_machinery',        N'ماشین‌آلات کشت',      6),
(10707, 'supply_need_type', 'expert_consultation',       N'مشاوره تخصصی',        7),
(10708, 'supply_need_type', 'financing',                 N'تأمین مالی',          8);

INSERT INTO lookups (id, domain, code, title, sort_order, is_active, meta)
SELECT r.id, r.domain, r.code, r.title, r.sort_order, 1, NULL
FROM @rows r
WHERE NOT EXISTS (
    SELECT 1 FROM lookups l WHERE l.domain = r.domain AND l.code = r.code
);

PRINT 'supply-request lookups seeded.';
