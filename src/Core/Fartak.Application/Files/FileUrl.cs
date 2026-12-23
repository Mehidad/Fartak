using System;
namespace Fartak.Application.Files
{
    // ساخت آدرس عمومی فایل پیوست + کد انواع ارجاع پیوست (الگوی EntityType + EntityId تجمع Attachment)
    public static class FileUrl
    {
        // عکس‌های خود پروندهٔ درخواست نهاده (بارگذاری کشاورز — آینده)
        public const string SupplyRequestEntityType = "supply_request";

        // عکس‌های گزارش بازدید مزرعهٔ کارشناس
        public const string SupplyRequestVisitEntityType = "supply_request_visit";

        // پیوستِ بارگذاری‌شده با POST /api/uploads/photos که هنوز به موجودیتی پیوند نخورده
        public const string UploadEntityType = "upload";

        // آدرس عمومی خواندن فایل (فرانت این آدرس را مستقیم در <img> استفاده می‌کند)
        public static string For(long attachmentId) => $"/api/files/{attachmentId}";
    }
}
