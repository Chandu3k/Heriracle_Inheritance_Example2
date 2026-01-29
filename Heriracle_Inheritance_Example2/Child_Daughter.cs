using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Heriracle_Inheritance_Example2
{
    internal class Child_Daughter:Father
    {
        public string daughterName= "Kmk_Daughter";

        public string DaughterName()
        {
            Console.WriteLine("Father_Name" + base.FatherName());
            return daughterName;
        }
    }
}
