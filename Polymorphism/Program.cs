using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal a;
            a = new Cat();
            a.Speak(); // Outputs: The cat says: Meow!
            a=new Dog();
            a.Speak(); // Outputs: The dog says: Woof!


        }
    }
}
