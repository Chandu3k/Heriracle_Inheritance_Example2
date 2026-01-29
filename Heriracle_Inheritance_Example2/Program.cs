using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Heriracle_Inheritance_Example2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Child_son obj_son = new Child_son();
            string sonname = obj_son.SonName("");
            Console.WriteLine("Son Name: " + sonname);
            Child_Daughter obj_daughter = new Child_Daughter();
            string daughtername = obj_daughter.DaughterName();
            Console.WriteLine("Daughter Name: " + daughtername);
            Console.ReadLine();
        }
    }
}
