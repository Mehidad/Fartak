using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Fartak.Application.Contract
{
    // ارسال پیامک عمومی (غیر OTP) — مثلاً اطلاع‌رسانی تخصیص پرونده به کارشناس
    // پیاده‌سازی در Infrastructure (الگوی ISmsOtpSender)؛ فعلاً لاگ می‌کند تا اتصال به سرویس پیامک
    public interface ISmsSender
    {
        Task SendAsync(string normalizedPhone, string message, CancellationToken ct);
    }
}
