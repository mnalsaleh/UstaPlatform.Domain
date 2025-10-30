namespace UstaPlatform.Pricing;

public interface IBasePriceProvider
{
    decimal GetBasePrice(string serviceType);
}

public sealed class SimpleBasePriceProvider : IBasePriceProvider
{
    private readonly Dictionary<string, decimal> _map = new()
    {
        ["Tesisat"] = 500,
        ["Elektrik"] = 450,
        ["Marangoz"] = 400
    };

    public decimal GetBasePrice(string serviceType)
        => _map.TryGetValue(serviceType, out var v) ? v : 350;
}
