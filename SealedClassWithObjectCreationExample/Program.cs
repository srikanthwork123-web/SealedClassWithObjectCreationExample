using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClassWithObjectCreationExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //we can create object for selead class.
            //normal class whaterver you are doing all the functionalities we can do it in selead class also.
            //But one condition never inherit selead class to some other class.if you inherit it will throw compile time error.
            Employee empObj=new Employee();
            empObj.DsiplayEmployeeData();
            Console.ReadLine();
        }
    }
}
