using Xunit;

public class DiscountTests
{
    [Fact]
    public void Apply_TenPercentOff100_Returns90()
    {
        Assert.Equal(90m, Discount.Apply(100m, 10));
    }
}
