using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ref_Out_In_Example
{
    public class Out
    {
      public  static void GetEmployee(out int employeeId)
        {
            employeeId = 101;
        }
    }
}
