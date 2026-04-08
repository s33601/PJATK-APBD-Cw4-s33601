namespace LegacyRenewalApp;

public interface ISupportFeeCalc
{
    DiscountResult CalculateSupport(string planCode);
}