//Strings are used for storing text.

//Strings are used for storing text.

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string greeting = "Hello";
            Console.WriteLine(greeting);
        }
    }
}

//output: Hello



//A string variable can contain many words, if you want:


using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string greeting = "Hello.";
            string greeting2 = "Nice to meet you!";
            Console.WriteLine(greeting);
            Console.WriteLine(greeting2);
        }
    }
}

//output

//Hello.
//Nice to meet you!



//String Length

//A string in C# is actually an object, which contain properties and methods that can perform certain operations on strings. For example, the length of a string can be found with the Length property:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string txt = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            Console.WriteLine("The length of the txt string is: " + txt.Length);
        }
    }
}


//output: The length of the txt string is: 26



//Other Methods

//There are many string methods available, for example ToUpper() and ToLower(), which returns a copy of the string converted to uppercase or lowercase:


using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string txt = "Hello World";
            Console.WriteLine(txt.ToUpper());   // Outputs "HELLO WORLD"
            Console.WriteLine(txt.ToLower());   // Outputs "hello world"
        }
    }
}

//output

//HELLO WORLD
//hello world




//String Concatenation

//The + operator can be used between strings to combine them. This is called concatenation:


using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string firstName = "John ";
            string lastName = "Doe";
            string name = firstName + lastName;
            Console.WriteLine(name);
        }
    }
}

//output:John Doe

//Note that we have added a space after "John" to create a space between firstName and lastName on print.


//You can also use the string.Concat() method to concatenate two strings:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string firstName = "John ";
            string lastName = "Doe";
            string name = string.Concat(firstName, lastName);
            Console.WriteLine(name);
        }
    }
}

//output: John Doe


//Adding Numbers and Strings

//WARNING!

//C# uses the + operator for both addition and concatenation.

//Remember: Numbers are added.Strings are concatenated.

//If you add two numbers, the result will be a number:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 10;
            int y = 20;
            int z = x + y;
            Console.WriteLine(z);
        }
    }
}

//output: 30


//If you add two strings, the result will be a string concatenation:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string x = "10";
            string y = "20";
            string z = x + y;
            Console.WriteLine(z);
        }
    }
}

//output:1020


//interpolation 

//Another option of string concatenation, is string interpolation, which substitutes values of variables into placeholders in a string. Note that you do not have to worry about spaces, like with concatenation:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string firstName = "John";
            string lastName = "Doe";
            string name = $"My full name is: {firstName} {lastName}";
            Console.WriteLine(name);
        }
    }
}

//output: My full name is: John Doe



//Access Strings

//You can access the characters in a string by referring to its index number inside square brackets [].

//This example prints the first character in myString:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string myString = "Hello";
            Console.WriteLine(myString[0]);
        }
    }
}

//output: H



//Note: String indexes start with 0: [0] is the first character. [1] is the second character, etc.

//This example prints the second character (1) in myString

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string myString = "Hello";
            Console.WriteLine(myString[1]);
        }
    }
}


//output: e



//You can also find the index position of a specific character in a string, by using the IndexOf() method:


using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string myString = "Hello";
            Console.WriteLine(myString.IndexOf("e"));
        }
    }
}


//output: 1


//Another useful method is Substring(), which extracts the characters from a string, starting from the specified character position/index, and returns a new string. This method is often used together with IndexOf() to get the specific character position:


using System;

namespace GetLastName
{
    class Program
    {
        static void Main()
        {
            // Full name
            string name = "John Doe";

            // Location of the letter D
            int charPos = name.IndexOf("D");

            // Get last name
            string lastName = name.Substring(charPos);

            // Print the result
            Console.WriteLine(lastName);
        }
    }
}


//output: Doe




//Special Characters

//Because strings must be written within quotes, C# will misunderstand this string, and generate an error:

string txt = "We are the so-called "Vikings" from the north.";


//The solution to avoid this problem, is to use the backslash escape character

//The backslash (\) escape character turns special characters into string characters:



//  escape character	Result	Description
//  \'	                '	    Single quote
//  \"	                "	    Double quote
//  \\	                \	    Backslash



//The sequence \"  inserts a double quote in a string:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string txt = "We are the so-called \"Vikings\" from the north.";
            Console.WriteLine(txt);
        }
    }
}


//output: We are the so-called "Vikings" from the north.


//The sequence \'  inserts a single quote in a string:


using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string txt = "It\'s alright.";
            Console.WriteLine(txt);
        }
    }
}


//output: It's alright.



//The sequence \\  inserts a single backslash in a string:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string txt = "The character \\ is called backslash.";
            Console.WriteLine(txt);
        }
    }
}


//output:  The character \ is called backslash.


//Other useful escape characters in C# are:


//   Code   Result	
//   \n	    New Line	
//   \t	    Tab	
//   \b	    Backspace










