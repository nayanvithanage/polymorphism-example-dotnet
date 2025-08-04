using System;
using System.Collections.Generic;

//Base class
public class Animal
{
    
    public virtual void MakeSound() // Virtual method to be overridden by derived classes
    {
        Console.WriteLine("Some generic animal sound");
    }
}