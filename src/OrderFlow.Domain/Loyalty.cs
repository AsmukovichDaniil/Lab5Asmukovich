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
    public static int PointsFor(Quote quote, CustomerTier tier, bool promoApplied, LoyaltyRules rules)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quote.Net, nameof(quote));
        if (promoApplied)
            return 0;

        int points = (int)(quote.Net / rules.PointsStep);
        if (tier == CustomerTier.VIP)
            points *= rules.VipMultiplier;
        return Math.Min(points, rules.MaxPoints);
    }
}
