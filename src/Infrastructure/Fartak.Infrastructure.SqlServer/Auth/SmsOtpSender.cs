using Fartak.Application.Contract;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fartak.Infrastructure.SqlServer.Auth
{
    public sealed class SmsOtpSender : ISmsOtpSender
    {
        private readonly ILogger<SmsOtpSender> _logger;

        public SmsOtpSender(ILogger<SmsOtpSender> logger) => _logger = logger;

        public Task SendOtpAsync(string normalizedPhone, string code, CancellationToken ct)
        {
            // در عملیات: اتصال به سرویس پیامک (کاوه‌نگار / ملی‌پیامک / ...)
            _logger.LogInformation("OTP برای {Phone}: {Code}", normalizedPhone, code);
            return Task.CompletedTask;
        }
    }
}
