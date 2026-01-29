using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Heriracle_Inheritance_Example2
{
    internal class Child_son:Father
    {
        public string SonName(string a)
        {
            a = "Kmk_Son";
            Console.WriteLine("Father_Name"+base.FatherName());
            return a;

        }
    }
}
