namespace LegacyRenewalApp;

public class CalculationResult
{
    public decimal Amount { get; set; }
    public string Notes { get; set; }
    
    public CalculationResult(decimal fee, string notes)
    {
        Amount = fee;
        Notes = notes;
    }
}