public static class Discount
{
    // Fixed: multiply first, then divide
    public static decimal Apply(decimal price, int percent)
    {
        return price - price * percent / 100;
    }
}
