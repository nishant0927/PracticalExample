using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collection_Example
{
    public class ListExample
    {
        public static void CallList()
        {
            List<string> name = new List<string>();
            name.Add("Nishant");
            name.Add("Prashant");
            name.Add("Ramesh");
            name.Add("Suresh");
            foreach(var item in name)
            {
                Console.WriteLine(item);
            }

        }

       
       
        
    }
}
