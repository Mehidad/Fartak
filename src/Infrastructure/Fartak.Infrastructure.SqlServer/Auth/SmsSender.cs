using Fartak.Application.Contract;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Infrastructure.SqlServer.Auth
{
    // پیامک عمومی (غیر OTP) — مثل اطلاع‌رسانی تخصیص پرونده به کارشناس
    // در عملیات: اتصال به سرویس پیامک (کاوه‌نگار / ملی‌پیامک / ...) — همان مسیر SmsOtpSender
    public sealed class SmsSender : ISmsSender
    {
        private readonly ILogger<SmsSender> _logger;

        public SmsSender(ILogger<SmsSender> logger) => _logger = logger;

        public Task SendAsync(string normalizedPhone, string message, CancellationToken ct)
        {
            _logger.LogInformation("SMS به {Phone}: {Message}", normalizedPhone, message);
            return Task.CompletedTask;
        }
    }
}
