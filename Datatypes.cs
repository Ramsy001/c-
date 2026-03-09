//A data type specifies the size and type of variable values.

//It is important to use the correct data type for the corresponding variable; to avoid errors, to save time and memory, but it will also make your code more maintainable and readable. The most common data types are:

/*Data Type	Size	Description
int	4 bytes	Stores whole numbers from -2,147,483,648 to 2,147,483,647
long	8 bytes	Stores whole numbers from -9,223,372,036,854,775,808 to 9,223,372,036,854,775,807
float	4 bytes	Stores fractional numbers. Sufficient for storing 6 to 7 decimal digits
double	8 bytes	Stores fractional numbers. Sufficient for storing 15 decimal digits
bool	1 byte	Stores true or false values
char	2 bytes	Stores a single character/letter, surrounded by single quotes
string	2 bytes per character	Stores a sequence of characters, surrounded by double quotes*/


//number 

/*Number types are divided into two groups:

Integer types stores whole numbers, positive or negative (such as 123 or -456), without decimals. Valid types are int and long. Which type you should use, depends on the numeric value.

Floating point types represents numbers with a fractional part, containing one or more decimals. Valid types are float and double.
*/

//Integer types

//int

/*The int data type can store whole numbers from -2147483648 to 2147483647. In general, and in our tutorial, the int data type is the preferred data type when we create variables with a numeric value.*/

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int myNum = 100000;
            Console.WriteLine(myNum);
        }
    }
}


//output: 100000


//Long

/*The long data type can store whole numbers from -9223372036854775808 to 9223372036854775807. This is used when int is not large enough to store the value. Note that you should end the value with an "L":*/


using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            long myNum = 15000000000L;
            Console.WriteLine(myNum);
        }
    }
}

//output: 15000000000


//Floating Point Types

/*You should use a floating point type whenever you need a number with a decimal, such as 9.99 or 3.14515.

The float and double data types can store fractional numbers. Note that you should end the value with an "F" for floats and "D" for doubles:*/

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            float myNum = 5.75F;
            Console.WriteLine(myNum);
        }
    }
}

//output: 5.75


//Double Example

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            double myNum = 19.99D;
            Console.WriteLine(myNum);
        }
    }
}

//output: 19.99

//Scientific Numbers

//A floating point number can also be a scientific number with an "e" to indicate the power of 10:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            float f1 = 35e3F;
            double d1 = 12E4D;
            Console.WriteLine(f1);
            Console.WriteLine(d1);
        }
    }
}

//output

//35000
//120000


//Booleans

//A boolean data type is declared with the bool keyword and can only take the values true or false:


using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isCSharpFun = true;
            bool isFishTasty = false;
            Console.WriteLine(isCSharpFun);   // Outputs True
            Console.WriteLine(isFishTasty);   // Outputs False    
        }
    }
}

//output

//True
//False


//Characters

//The char data type is used to store a single character. The character must be surrounded by single quotes, like 'A' or 'c':

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            char myGrade = 'B';
            Console.WriteLine(myGrade);
        }
    }
}

//output: 'B'


//Strings

//The string data type is used to store a sequence of characters (text). String values must be surrounded by double quotes:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string greeting = "Hello World";
            Console.WriteLine(greeting);
        }
    }
}


//output: Hello World


