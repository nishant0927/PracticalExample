using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collection_Example
{
    public class HasSetExample
    {
        public static void CallHashSet()
        {
            HashSet<string> name = new HashSet<string>();
            name.Add("Nishant");
            name.Add("Prashant");
            name.Add("Ramesh");
            name.Add("Suresh");
            name.Add("Nishant");
            foreach (var item in name)
            {
                Console.WriteLine(item);
                Console.WriteLine("Count of HashSet: " + name.Count);
            }
        }
    }
}
