namespace StockFlow.Application.Interfaces;

public interface IDateRangeService
{
    (DateTime InicioUtc, DateTime FinUtc) GetUtcRangeForLocalDate(DateTime localDate);
    DateTime GetNowLocal();
}

