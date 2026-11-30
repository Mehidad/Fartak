using Fartak.Application.Contract;

namespace Fartak.Infrastructure.SimpleDateTime
{
    internal sealed class DateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
       
    }
}
