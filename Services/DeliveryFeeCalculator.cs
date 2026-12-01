namespace ParcelTrack.Services;
public interface IDeliveryFeeCalculator
{
    decimal CalculateFee(decimal weightKg, string parish);
}

public class DeliveryFeeCalculator : IDeliveryFeeCalculator
{
    public decimal CalculateFee(decimal weightKg, string parish)
    {
        decimal fee = 500m + (150m * (decimal)Math.Ceiling((double)weightKg));
        if (!string.Equals(parish, "Kingston", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(parish, "St Andrew", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(parish, "St. Andrew", StringComparison.OrdinalIgnoreCase))
        {
            fee += 300m;
        }
        return fee;
    }
}
