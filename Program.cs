using System.Text;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GNET_C__BASICS07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question one
            //A)
            //Method overloading occurs when multiple methods,
            //have the same name but different parameter lists (different number, types, or order of parameters).
            //It allows performing similar operations in different ways. It is an example of compile-time polymorphism.
            // Method overriding occurs when a derived class provides a new implementation of a method already
            // defined in its base class. The base method must be declared as virtual or abstract,
            // and the derived class uses the override keyword.It is an example of runtime polymorphism.
            // B)
            // Static binding is the process of determining which method to call at compile time
            // .The method call is resolved before the program runs
            //Dynamic binding is the process of determining which method to call at runtime based on
            //the actual type of the object.It is commonly used with virtual and overridden method
            #endregion
            #region Question two
            // a) What is the purpose of the sealed keyword when applied to a class?
            //The sealed keyword prevents a class from being inherited by other classes.
            //It is used to stop further inheritance and protect the class implementation from being extended or modified through inheritance.
            // b) What is the difference between a sealed class and a sealed method?
            //A sealed class prevents other classes from inheriting from it,
            //while a sealed method prevents derived classes from overriding that method again.
             //c) Can a sealed method be overridden? Why?
          //No, a sealed method cannot be overridden again in further derived classes because the sealed keyword prevents any additional overriding.
         //Asealed method must first be overridden using the override keyword
        //before it can be marked as sealed.
            #endregion
        }
    }
}
