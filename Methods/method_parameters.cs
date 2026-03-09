//Parameters and Arguments

//Information can be passed to methods as parameter. Parameters act as variables inside the method.

//They are specified after the method name, inside the parentheses. You can add as many parameters as you want, just separate them with a comma.

/*The following example has a method that takes a string called fname as parameter. When the method is called, we pass along a first name, which is used inside the method to print the full name:*/
using System;

namespace MyApplication
{
    class Program
    {
        static void MyMethod(string fname)
        {
            Console.WriteLine(fname + " Refsnes");
        }

        static void Main(string[] args)
        {
            MyMethod("Liam");
            MyMethod("Jenny");
            MyMethod("Anja");
        }
    }
}


//output

//Liam Refsnes
//Jenny Refsnes
//Anja Refsnes




//Multiple Parameters

//You can have as many parameters as you like, just separate them with commas


using System;

namespace MyApplication
{
    class Program
    {
        static void MyMethod(string fname, int age)
        {
            Console.WriteLine(fname + " is " + age);
        }

        static void Main(string[] args)
        {
            MyMethod("Liam", 5);
            MyMethod("Jenny", 8);
            MyMethod("Anja", 31);
        }
    }
}


//output

//Liam is 5
//Jenny is 8
//Anja is 31



//Default Parameter Value

//You can also use a default parameter value, by using the equals sign(=).

//If we call the method without an argument, it uses the default value ("Norway"):


using System;

namespace MyApplication
{
    class Program
    {
        static void MyMethod(string country = "Norway")
        {
            Console.WriteLine(country);
        }

        static void Main(string[] args)
        {
            MyMethod("Sweden");
            MyMethod("India");
            MyMethod();
            MyMethod("USA");
        }
    }
}


//output

//Sweden
//India
//Norway
//USA



//Return Value

//If you want the method to return a value, you can use a primitive data type (such as int or double) instead of void, and use the return keyword inside the method:


using System;

namespace MyApplication
{
    class Program
    {
        static int MyMethod(int x)
        {
            return 5 + x;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(MyMethod(3));
        }
    }
}


//output: 8


using System;

namespace MyApplication
{
    class Program
    {
        static int MyMethod(int x, int y)
        {
            return x + y;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(MyMethod(5, 3));
        }
    }
}


//output: 8


using System;

namespace MyApplication
{
    class Program
    {
        static int MyMethod(int x, int y)
        {
            return x + y;
        }

        static void Main(string[] args)
        {
            int z = MyMethod(5, 3);
            Console.WriteLine(z);
        }
    }
}


//output: 8


//Named Arguments

//It is also possible to send arguments with the key: value syntax.

//That way, the order of the arguments does not matter:



using System;

namespace MyApplication
{
    class Program
    {
        static void MyMethod(string child1, string child2, string child3)
        {
            Console.WriteLine("The youngest child is: " + child3);
        }

        static void Main(string[] args)
        {
            MyMethod(child3: "John", child1: "Liam", child2: "Liam");
        }
    }
}


//output: The youngest child is: John





