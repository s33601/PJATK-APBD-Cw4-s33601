namespace LegacyRenewalApp;

public class PaymentFees : IPaymentSupport
{
    public DiscountResult CalculateFee(decimal amount, decimal supportFee, string normalizedPaymentMethod)
    {
        if (normalizedPaymentMethod == "CARD")
        {
            var paymentFee = (amount + supportFee) * 0.02m;
           
            return new DiscountResult((amount + supportFee) * 0.02m, "card payment fee; ");
        }
        else if (normalizedPaymentMethod == "BANK_TRANSFER")
        {
            var paymentFee = (amount + supportFee) * 0.01m;
            return new DiscountResult((amount + supportFee) * 0.01m, "bank transfer fee; ");
        }
        else if (normalizedPaymentMethod == "PAYPAL")
        {
            var paymentFee = (amount + supportFee) * 0.035m;
            return new DiscountResult((amount + supportFee) * 0.035m, "paypal fee; ");
        }
        else if (normalizedPaymentMethod == "INVOICE")
        {
            var paymentFee = 0m;
            
            return new DiscountResult((amount + supportFee) * 0m, "invoice payment; ");
            
        }
        else
        {
            return new DiscountResult(0m,"Unsupported payment method");
        }
        
    }
}