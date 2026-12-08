using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ref_Out_In_Example
{
    public class Ref
    {
      public  static void UpdateSalary(ref decimal salary)
        {
            salary = salary + 5000;
        }
    }
}
