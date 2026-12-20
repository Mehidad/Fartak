-- ============================================================
-- گام پیش‌نیاز migration مچ‌کردن کارشناس — اجرا در SSMS روی FartakDb
-- (قبل از «dotnet ef migrations add ExpertMatchingAndRemoveIdentity»)
--
-- چرا: EF ستون حذف‌شدهٔ region_id را با ستون تازهٔ assignment_source_id
-- (هر دو bigint nullable) rename می‌کند؛ اگر ردیف‌های قدیمی region داشته باشند،
-- FK جدید به lookups می‌شکند. با NULL کردن مقادیر قدیمی، rename بی‌خطر می‌شود
-- و وضعیت نهایی schema دقیقاً برابر drop/add است.
-- اجرای مجدد امن است (idempotent).
-- ============================================================

IF OBJECT_ID('dbo.supply_requests', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.supply_requests', 'region_id') IS NOT NULL
BEGIN
    UPDATE dbo.supply_requests SET region_id = NULL WHERE region_id IS NOT NULL;
    PRINT 'region_id values cleared (pre-migration safety).';
END
ELSE
    PRINT 'supply_requests.region_id not found — nothing to do.';
