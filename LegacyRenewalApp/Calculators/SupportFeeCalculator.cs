namespace LegacyRenewalApp;

public class SupportFeeCalculator : ISupportFeeCalc
{
    public DiscountResult CalculateSupport(string normalizedPlanCode)
    {
      
            if (normalizedPlanCode == "START")
            {
                return new DiscountResult(250m, "premium support included; ");
            }
            else if (normalizedPlanCode == "PRO")
            {
                return new DiscountResult(400m, "premium support included; ");
            }
            else if (normalizedPlanCode == "ENTERPRISE")
            {
                return new DiscountResult(700m, "premium support included; ");
            }

            return new DiscountResult(0m, "");
    }
}