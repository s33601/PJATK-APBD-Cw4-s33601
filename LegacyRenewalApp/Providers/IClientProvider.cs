namespace LegacyRenewalApp;

public interface IClientProvider
{
    public Customer GetById(int customerId);
}