using DinnerHost.Application.Common.Interface.Services;

namespace DinnerHost.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}