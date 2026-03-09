//To output values or print text in C#, you can use the WriteLine() method:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
        }
    }
}

//output: "Hello World"

//You can also output numbers and perform a calculation

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(3 + 3);
        }
    }
}

//output: 6



//The Write Method

/*There is also a Write() method, which is similar to WriteLine().

The only difference is that it does not insert a new line at the end of the output:*/

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Hello World! ");
            Console.Write("I will print on the same line.");
        }
    }
}

//output: "Hello World! I will print on the same line."



