using System;

using System.Collections.Generic;
using LegacyRenewalApp.Tax;


namespace LegacyRenewalApp
{
    
    public class SubscriptionRenewalService
    {
        private IClientProvider clientProvider;
        private PlanProvider planProvider;
        private IEnumerable<IDiscountChoose> discounts;
        private ITaxProvider taxProvider;
        private ISupportFeeCalc supportFeeCalc;
        private IPaymentSupport paymentSupport;
        public SubscriptionRenewalService() : this(
            new SubscriptionPlanRepository(), 
            new CustomerRepository(),
            new List<IDiscountChoose> { new TeamDiscount(), new LoyaltyDiscount() },
            new TaxProvider(),
            new SupportFeeCalculator(),
            new PaymentFees())
        {
        }
        public SubscriptionRenewalService(PlanProvider planProvider, 
            IClientProvider clientProvider, 
            IEnumerable<IDiscountChoose> discounts,
            ITaxProvider taxProvider, 
            ISupportFeeCalc supportFeeCalc,
            IPaymentSupport paymentSupport)
        {
            this.discounts = discounts;
            this.planProvider = planProvider;
            this.clientProvider = clientProvider;
            this.taxProvider = taxProvider;
            this.supportFeeCalc = supportFeeCalc;
            this.paymentSupport = paymentSupport;
        }
        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException("Customer id must be positive");
            }

            if (string.IsNullOrWhiteSpace(planCode))
            {
                throw new ArgumentException("Plan code is required");
            }

            if (seatCount <= 0)
            {
                throw new ArgumentException("Seat count must be positive");
            }

            if (string.IsNullOrWhiteSpace(paymentMethod))
            {
                throw new ArgumentException("Payment method is required");
            }
            
            
            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();
            var customer = this.clientProvider.GetById(customerId);
            var plan = this.planProvider.GetByCode(normalizedPlanCode);
                

            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }

            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
            decimal discountAmount = 0m;
            string notes = string.Empty;
            
             foreach (var discount in this.discounts)
            {
                
                var wynik = discount.DiscountCalc(customer, baseAmount, plan, seatCount, useLoyaltyPoints);
                discountAmount += wynik.Amount;
                notes += wynik.Notes;
            }
              decimal subtotalAfterDiscount = baseAmount - discountAmount;

              if (subtotalAfterDiscount < 300m)
              {
                  subtotalAfterDiscount = 300m;
                  notes += "minimum invoice amount applied; ";
              }

              decimal supportFee = 0m;
            if (includePremiumSupport)
            {
                var supportRes = this.supportFeeCalc.CalculateSupport(normalizedPlanCode);
                supportFee = supportRes.Amount;
                notes += supportRes.Notes;
            }
            
            var paymentRes = this.paymentSupport.CalculateFee(subtotalAfterDiscount, supportFee, normalizedPaymentMethod);
            decimal paymentFee = paymentRes.Amount;
            notes += paymentRes.Notes;
            
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxProvider.CalculateTax(taxBase, customer.Country);
            decimal finalAmount = taxBase + taxAmount;

            
            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }

            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(paymentFee, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),
                Notes = notes.Trim(),
                GeneratedAt = DateTime.UtcNow
            };

            LegacyBillingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string subject = "Subscription renewal invoice";
                string body =
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

                LegacyBillingGateway.SendEmail(customer.Email, subject, body);
            }

            return invoice;
        }
    }
}
