using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class PaymentService
    {
        public virtual void ProcessPayment(decimal amount)
        {
            Console.WriteLine("Processing payment...");
        }
    }

    public class CreditCardPayment : PaymentService
    {
        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine(
                $"Processing Credit Card payment: {amount}");
        }
    }

    public class UPIPayment : PaymentService
    {
        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine(
                $"Processing UPI payment: {amount}");
        }
    }

    public class NetBankingPayment : PaymentService
    {
        public override void ProcessPayment(decimal amount)
        {
            Console.WriteLine(
                $"Processing Net Banking payment: {amount}");
        }
    }




}
