using FluentAssertions;
using OrderFlow.Domain;

namespace OrderFlow.Domain.Tests;

/// <summary>Pricing rules exercised with compact, explicit inputs (arrange, act, assert).</summary>
public class PricingTests
{
    private readonly PricingRules _rules = new();

    [Theory]
    [InlineData(999.99, false)]
    [InlineData(1000.00, false)]
    [InlineData(1000.01, true)]
    public void Discount_threshold_is_exclusive_by_default(decimal subtotal, bool expected)
    {
        // Arrange: the default policy has an exclusive 1,000 threshold.
        // Act
        var actual = Pricing.OverThreshold(subtotal, _rules);
        // Assert
        actual.Should().Be(expected);
    }

    [Theory]
    [InlineData(CustomerTier.Regular, false, 0.10)]
    [InlineData(CustomerTier.VIP, false, 0.15)]
    [InlineData(CustomerTier.Regular, true, 0.15)]
    [InlineData(CustomerTier.VIP, true, 0.20)]
    public void Discount_rate_combines_tier_and_promo(CustomerTier tier, bool promo, decimal expected)
    {
        var actual = Pricing.DiscountRate(1200m, tier, promo, _rules);
        actual.Should().Be(expected);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(100, 50)]
    [InlineData(2000, 50)]
    [InlineData(2000.01, 0)]
    public void Shipping_uses_flat_fee_through_free_shipping_boundary(decimal amount, decimal expected)
    {
        var actual = Pricing.ShippingFor(amount, _rules);
        actual.Should().Be(expected);
    }

    [Fact]
    public void Subtotal_sums_each_price_times_quantity()
    {
        var lines = new[]
        {
            new OrderLine { ProductName = "Desk", UnitPrice = 499m, Quantity = 2 },
            new OrderLine { ProductName = "Clip", UnitPrice = .10m, Quantity = 2 }
        };
        var actual = Pricing.Subtotal(lines);
        actual.Should().Be(998.20m);
    }

    [Theory]
    [InlineData(1200, 120, 50, 1080, 226, 1356)]
    [InlineData(1200, 180, 50, 1020, 214, 1284)]
    public void Calculate_returns_consistent_regular_and_vip_totals(decimal subtotal, decimal discount,
        decimal shipping, decimal net, decimal vat, decimal total)
    {
        var lines = new[] { new OrderLine { ProductName = "Desk", UnitPrice = subtotal, Quantity = 1 } };
        var tier = discount == 120m ? CustomerTier.Regular : CustomerTier.VIP;
        var actual = Pricing.Calculate(lines, tier, false, _rules);
        actual.Should().Be(new OrderTotals(subtotal, discount, shipping, net, vat, total));
    }

    [Theory]
    [InlineData(1.005, 1.01)]
    [InlineData(1.004, 1.00)]
    public void Round_uses_away_from_zero_for_half_cents(decimal input, decimal expected)
    {
        Pricing.Round(input).Should().Be(expected);
    }
}
