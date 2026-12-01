namespace StockFlow.Domain.Common;

public static class Redondeo
{
    public static decimal Costo(decimal valor) =>
        Math.Round(valor, 4, MidpointRounding.AwayFromZero);

    public static decimal Total(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);

    public static decimal Cantidad(decimal valor) =>
        Math.Round(valor, 3, MidpointRounding.AwayFromZero);
}

