namespace LegacyRenewalApp;

public class LoyaltyDiscount : IDiscountChoose
{
    public DiscountResult DiscountCalc(Customer customer, decimal amount, SubscriptionPlan subscriptionPlan, 
        int seatCount, bool useLoyaltyPoints)
    {
        
        if (useLoyaltyPoints && customer.LoyaltyPoints > 0)
        {
            int pointsToUse = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;
            return new DiscountResult(pointsToUse ,$"loyalty points used: {pointsToUse}; ");
        }

        return new DiscountResult(0m, "");
    }

}
