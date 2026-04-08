namespace LegacyRenewalApp;

public interface PlanProvider
{
    public SubscriptionPlan GetByCode(string code);
}