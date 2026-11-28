using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fartak.Domain.Framework;

namespace Fartak.Domain.Sale.Events
{
    // به‌روزرسانی درجهٔ کیفی تجمیعی لات
    public sealed record SaleGradeSetEvent(
        long saleId,
        string? oldGradeTitle,
        string? newGradeTitle) : IDomainEvent
    {
        public DateTime OccurredOn { get; } = DateTime.UtcNow;
    }
}
