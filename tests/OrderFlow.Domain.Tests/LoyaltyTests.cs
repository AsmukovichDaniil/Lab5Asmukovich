using OrderFlow.Domain;

namespace OrderFlow.Domain.Tests;

public class LoyaltyTests
{
    [Fact]
    public void An_empty_quote_earns_no_points()
    {
        int points = Loyalty.PointsFor(default, CustomerTier.Regular, promoApplied: false, Policy.Loyalty);

        points.Should().Be(0);
    }
}
