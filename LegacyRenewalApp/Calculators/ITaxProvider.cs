namespace LegacyRenewalApp.Tax;

public interface ITaxProvider
{
    public decimal CalculateTax(decimal baseAmount, string country);
}