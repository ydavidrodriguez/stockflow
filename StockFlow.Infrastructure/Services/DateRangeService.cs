using StockFlow.Application.Interfaces;

namespace StockFlow.Infrastructure.Services;

public class DateRangeService : IDateRangeService
{
    private readonly TimeZoneInfo _businessTimeZone = ResolveBusinessTimeZone();

    public (DateTime InicioUtc, DateTime FinUtc) GetUtcRangeForLocalDate(DateTime localDate)
    {
        DateTime cleanLocalDate;
        if (localDate.Kind == DateTimeKind.Utc)
        {
            cleanLocalDate = localDate.TimeOfDay == TimeSpan.Zero
                ? new DateTime(localDate.Year, localDate.Month, localDate.Day)
                : TimeZoneInfo.ConvertTimeFromUtc(localDate, _businessTimeZone).Date;
        }
        else
        {
            cleanLocalDate = localDate.Date;
        }

        var inicioLocal = cleanLocalDate;
        var finLocal = inicioLocal.AddDays(1);

        var inicioUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(inicioLocal, DateTimeKind.Unspecified), _businessTimeZone);
        var finUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(finLocal, DateTimeKind.Unspecified), _businessTimeZone);

        return (inicioUtc, finUtc);
    }

    public DateTime GetNowLocal()
    {
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _businessTimeZone);
    }

    private static TimeZoneInfo ResolveBusinessTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
        }
        catch (TimeZoneNotFoundException)
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            }
            catch
            {
                return TimeZoneInfo.CreateCustomTimeZone("Colombia_Standard_Time", TimeSpan.FromHours(-5), "Colombia Time", "Colombia Time");
            }
        }
    }
}

