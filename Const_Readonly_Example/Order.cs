using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Const_Readonly_Example
{
    public class Order
    {
        // Fixed value for every order
        public const decimal GST_RATE = 18;

        // Unique order ID
        public readonly int OrderId;

        // Constructor
        public Order(int id)
        {
            OrderId = id;
        }

        public decimal CalculateGST(decimal amount)
        {
            return amount * GST_RATE / 100;
        }
    }
}
