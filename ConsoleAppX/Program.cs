using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppX
{
    internal class Program
    {
        static void Main(string[] args)
        {
            stu stu1 = new stu();
            model data = new model();
            data.add("ipg101", 80);
            data.add("gde101", 90);
            data.add("gma101", 85);
            stu1.add(1, data, 1, "mxm", 26);
            stu1.print();
        }
    }
}
