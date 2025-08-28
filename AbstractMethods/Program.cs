using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractMethods
{
    /*
         * Abstract class:  
         * Abstract class  consists of abstact members and non abstract memebrs
         * / Abstract class
    /*
     * Abstract classes cannot be instantiated, but they can be inherited.
     * Abstract classes can contain abstract methods (without a body) 
     * and concrete methods (with a body).
     * Abstract methods must be implemented in derived classes.
     * Abstract classes can also contain fields, properties, and constructors.
     * Abstract classes are used to provide a common base for derived classes.
     * Syntax:
     * abstract class ClassName
     * {
     * }
     * Abstract class:
While defining a class if we have used abstract keyword which is called as Abstract class.
Abstract class is a collection of abstract members and non abstract members.
What do you mean by abstract memebers?
While defining  a class members if we have used abstract keyword which is called as abstract members.
Abstract members are empty members which will have only declration with in abstract class 
        we have to define or
Implement these abstract members 
With in derived class by using override keyword.
What do you mean by declaration and what do you mean by definition?
Interal void show(); //declaration
{
Console.WriteLine(“show method is calling”);
}
//definition
A field cannot be abstract.
We can have abstract methods.
Internal abstract void show();
We cannot have abstract constructor.
Abstract class can contain a constructor which is non abstract
Abstract members access modifiers should not be private because we should implement those abstract members in derived class by using override keyword.
Static members cannot be abstract.
By default abstract member is a virtual member.
A class which contains normal members or non abstract members or concrete members is called as
        normal class.
A class which contains abstract members and non abstract members is called as abstract class 
        which is
Partially implemented class.
Abstract class cannot be instanciated but we can create reference varibles.

         */
    abstract class Bike
    {
        internal void Start()
        {
            Console.WriteLine("Bike is starting");
        }
        internal void Stop()
        {
            Console.WriteLine("Bike is stopping");
        }
        internal abstract void Ride();

        // Abstract method
        internal abstract void Park(); // Another abstract method
    }
    class Honda : Bike
    {
        internal override void Ride()
        {
            Console.WriteLine("Honda is riding");
        }
        internal override void Park()
        {
            Console.WriteLine("Honda is parked");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Bike b = new Honda(); // Abstract class reference variable
            b.Start(); // Calling concrete method from abstract class
            b.Ride(); // Calling overridden method from derived class
            b.Park(); // Calling another overridden method from derived class
            b.Stop(); // Calling another concrete method from abstract class

        }
    }
}
