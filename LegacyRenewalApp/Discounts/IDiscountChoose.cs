namespace LegacyRenewalApp;

public interface IDiscountChoose
{
    public DiscountResult DiscountCalc(Customer customer, decimal amount, SubscriptionPlan subscriptionPlan , int seatCount, bool useLoyaltyPoints);
}