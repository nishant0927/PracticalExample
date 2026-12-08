using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ref_Out_In_Example
{
    public class In
    {
      public  static void CalculateBonus(in decimal salary)
        {
            decimal bonus = salary * 0.10m;

            Console.WriteLine(bonus); // 3000
        }
    }
}
