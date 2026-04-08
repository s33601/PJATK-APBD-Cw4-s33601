namespace LegacyRenewalApp;

public interface IPaymentSupport

{

    DiscountResult CalculateFee(decimal amount, decimal supportFee, string paymentMethod);
}