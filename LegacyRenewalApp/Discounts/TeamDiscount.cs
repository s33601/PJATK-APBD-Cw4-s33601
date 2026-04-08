namespace LegacyRenewalApp;

public class TeamDiscount : IDiscountChoose
{
    public DiscountResult DiscountCalc(Customer customer, decimal amount, SubscriptionPlan subscriptionPlan, int seatCount,
        bool useLoyaltyPoints)
    {
        if (seatCount >= 50)
        {
            return new DiscountResult(amount*0.12m, "large team discount; "); }
        else if (seatCount >= 20)
        {
            return new DiscountResult(amount*0.08m, "medium team discount; "); }
        else if (seatCount >= 10)
        {
            return new DiscountResult(amount*0.04m, "small team discount; "); 
        }

        return new DiscountResult(amount*0m,"");
    }
}