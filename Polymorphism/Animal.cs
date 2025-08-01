using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    public class Animal
    {
        public virtual void Speak()
        {
            Console.WriteLine("The animal makes a sound.");
        }
    }
    public class  Cat : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("The cat says: Meow!");
        }
    }
    public class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("The dog says: Woof!");
        }
    }   
}
