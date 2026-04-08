namespace LegacyRenewalApp.Tax;

public class TaxProvider : ITaxProvider
{
    public decimal CalculateTax(decimal baseAmount, string Country)
    {
        decimal taxRate = 0.2m;
        if (Country == "Poland")
        {
            taxRate = 0.23m;
        }
        else if (Country == "Germany")
        {
            taxRate = 0.19m;
        }
        else if (Country == "Czech Republic")
        {
            taxRate = 0.21m;
        }
        else if (Country == "Norway")
        {
            taxRate = 0.25m;
        }
        return baseAmount * taxRate;
    }
}