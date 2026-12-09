using FluentAssertions;
using OrderFlow.Domain;

namespace OrderFlow.Domain.Tests;

public class R2_PromoUnderThresholdTests
{
    [Theory]
    [InlineData(CustomerTier.Regular)]
    [InlineData(CustomerTier.VIP)]
    public void A_promo_under_1000_gives_five_percent_for_either_tier(CustomerTier tier)
    {
        var rules = new PricingRules();

        decimal rate = Pricing.DiscountRate(500.00m, tier, promoApplies: true, rules);

        rate.Should().Be(0.05m, because: "the promo adds five percent even when the tier threshold is not met");
    }
}

public class R9_FullAddressTests
{
    [Fact]
    public void A_full_address_joins_street_city_and_country_with_commas()
    {
        var customer = new Customer { Address = "Svobody Ave 10", City = "Lviv", Country = "Ukraine" };

        string address = customer.FullAddress;

        address.Should().Be("Svobody Ave 10, Lviv, Ukraine");
    }

    [Fact]
    public void An_empty_city_keeps_an_empty_comma_separated_slot()
    {
        var customer = new Customer { Address = "Svobody Ave 10", City = "", Country = "Ukraine" };

        string address = customer.FullAddress;

        address.Should().Be("Svobody Ave 10, , Ukraine", because: "this records current behavior; whether the blank slot is desirable needs a product decision");
    }
}
