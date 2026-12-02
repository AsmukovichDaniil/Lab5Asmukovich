namespace OrderFlow.Domain;

/// <summary>Parameters of the approved loyalty-points policy.</summary>
public sealed class LoyaltyRules
{
    public decimal PointsStep { get; init; } = 10m;
    public int VipMultiplier { get; init; } = 2;
    public int MaxPoints { get; init; } = 500;
}

/// <summary>Computes the loyalty points earned by a quote.</summary>
public static class Loyalty
{
    public static int PointsFor(Quote quote, CustomerTier tier, bool promoApplied, LoyaltyRules rules) =>
        quote.Net >= rules.PointsStep ? 1 : 0;
}
