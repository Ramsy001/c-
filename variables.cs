//Variables are containers for storing data values.

/*int - stores integers (whole numbers), without decimals, such as 123 or -123
double - stores floating point numbers, with decimals, such as 19.99 or -19.99
char - stores single characters, such as 'a' or 'B'. Char values are surrounded by single quotes
string - stores text, such as "Hello World". String values are surrounded by double quotes
bool - stores values with two states: true or false*/

//Declaring (Creating) Variables

//To create a variable, specify the type and assign it a value:

//Syntax

type variableName = value;

/*Where type is a C# type (such as int or string), and variableName is the name of the variable (such as x or name). The equal sign is used to assign values to the variable.
 */


//Create a variable called name of type string and assign it the value "John":

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string name = "John";
            Console.WriteLine(name);
        }
    }
}

//output: "John"


//To create a variable that should store a number, look at the following example:

//Create a variable called myNum of type int and assign it the value 15:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int myNum = 15;
            Console.WriteLine(myNum);
        }
    }
}

//output:15


//You can also declare a variable without assigning the value, and assign the value later:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int myNum;
            myNum = 15;
            Console.WriteLine(myNum);
        }
    }
}

//output: 15


//Note that if you assign a new value to an existing variable, it will overwrite the previous value:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int myNum = 15;
            myNum = 20;
            Console.WriteLine(myNum);
        }
    }
}

//output: 20


//A demonstration of how to declare variables of other types

int myNum = 5;
double myDoubleNum = 5.99D;
char myLetter = 'D';
bool myBool = true;
string myText = "Hello";



//Constants 

//If you don't want others (or yourself) to overwrite existing values, you can add the const keyword in front of the variable type.

//This will declare the variable as "constant", which means unchangeable and read-only:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            const int myNum = 15;
            myNum = 20;
            Console.WriteLine(myNum);
        }
    }
}


//Display Variables

//The WriteLine() method is often used to display variable values to the console window.
//To combine both text and a variable, use the + character:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string name = "John";
            Console.WriteLine("Hello " + name);
        }
    }
}

//output: "Hello John"

//You can also use the + character to add a variable to another variable:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            string firstName = "John ";
            string lastName = "Doe";
            string fullName = firstName + lastName;
            Console.WriteLine(fullName);
        }
    }
}

//John Doe

//For numeric values, the + character works as a mathematical operator (notice that we use int (integer) variables here):

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 5;
            int y = 6;
            Console.WriteLine(x + y);
        }
    }
}

//output:11

/*x stores the value 5
y stores the value 6
Then we use the WriteLine() method to display the value of x + y, which is 11*/


// Multiple Variables

//To declare more than one variable of the same type, use a comma-separated list:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 5, y = 6, z = 50;
            Console.WriteLine(x + y + z);
        }
    }
}

//output: 61


//You can also assign the same value to multiple variables in one line:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int x, y, z;
            x = y = z = 50;
            Console.WriteLine(x + y + z);
        }
    }
}

//output: 150


//C# identifiers

/*All C# variables must be identified with unique names.

These unique names are called identifiers.

Identifiers can be short names (like x and y) or more descriptive names (age, sum, totalVolume).

Note: It is recommended to use descriptive names in order to create understandable and maintainable code:*/


using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            // Good
            int minutesPerHour = 60;

            // OK, but not so easy to understand what m actually is
            int m = 60;

            Console.WriteLine(minutesPerHour);
            Console.WriteLine(m);
        }
    }
}


//output: 60
// 60

/*The general rules for naming variables are:

Names can contain letters, digits and the underscore character (_)
Names must begin with a letter or underscore
Names should start with a lowercase letter, and cannot contain whitespace
Names are case-sensitive ("myVar" and "myvar" are different variables)
Reserved words (like C# keywords, such as int or double) cannot be used as names*/

