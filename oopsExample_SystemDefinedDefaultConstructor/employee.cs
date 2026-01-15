using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsExample_SystemDefinedDefaultConstructor
{
    internal class employee
    {
        //instance variables or non static variables or class members
        int eno;
        string ename;
        int esal;
        //*************here i am not created any constructor***8compiler will generate one
        //system defined default constructor and assign the data to this instance variable
        public void displayempinfo()
        {
            Console.WriteLine("emp no is:" + eno);
            Console.WriteLine("emp name is:" + ename);
            Console.WriteLine("salry is:" + esal);
        }
    }
}
