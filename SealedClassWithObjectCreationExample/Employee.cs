using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SealedClassWithObjectCreationExample
{
    //If you want to restrict this class to inherit to some other class just use sealed keyword.
    //selead keyword restrict the inheritence
    internal sealed class Employee
    {
        public int Id;
        public Employee() 
        {
            Id = 100;
        }
        public void DsiplayEmployeeData()
        {
            Console.WriteLine("I am employeeclassmethod");
        }
    }
}
