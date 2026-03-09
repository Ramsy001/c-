//Operators are used to perform operations on variables and values.

//In the example below, we use the + operator to add together two values:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 100 + 50;
            Console.WriteLine(x);
        }
    }
}

//Although the + operator is often used to add together two values, like in the example above, it can also be used to add together a variable and a value, or a variable and another variable:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int sum1 = 100 + 50;     // 150 (100 + 50)
            int sum2 = sum1 + 250;   // 400 (150 + 250)
            int sum3 = sum2 + sum2;  // 800 (400 + 400)
            Console.WriteLine(sum1);
            Console.WriteLine(sum2);
            Console.WriteLine(sum3);
        }
    }
}

//output: 150
//400
//800


//ARITHMETIC OPERATORS

//Arithmetic operators are used to perform common mathematical operations:


//Operator     Name	            Description	                             Example	
// +	       Addition	        Adds together two values	             x + y	
// -	       Subtraction	    Subtracts one value from another	     x - y	
// *	       Multiplication	Multiplies two values	                 x * y	
// /	       Division	        Divides one value by another	         x / y	
// %	       Modulus	        Returns the division remainder	         x % y	
// ++	       Increment	    Increases the value of a variable by 1   x++	
// --	       Decrement	    Decreases the value of a variable by 1   x--


//ASSIGNMENT OPERATORS

//Assignment operators are used to assign values to variables.

//In the example below, we use the assignment operator (=) to assign the value 10 to a variable called x:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 10;
            Console.WriteLine(x);
        }
    }
}

//ouput: 10



//The addition assignment operator (+=) adds a value to a variable:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 10;
            x += 5;
            Console.WriteLine(x);
        }
    }
}

//output: 15




// Operator Example	  Same As	
// =	    x = 5	  x = 5	
// +=	    x += 3	  x = x + 3	
// -=	    x -= 3	  x = x - 3	
// *=	    x *= 3	  x = x * 3	
// /=	    x /= 3	  x = x / 3	
// %=	    x %= 3	  x = x % 3	
// &=	    x &= 3	  x = x & 3	
// |=	    x |= 3	  x = x | 3	
// ^=	    x ^= 3	  x = x ^ 3	
// >>=	    x >>= 3	  x = x >> 3	
// <<=	    x <<= 3	  x = x << 3


//COMPARISON OPERATORS

//Comparison operators are used to compare two values (or variables). This is important in programming, because it helps us to find answers and make decisions.

//The return value of a comparison is either True or False. These values are known as Boolean values, and you will learn more about them in the Booleans and If..Else chapter.

//In the following example, we use the greater than operator (>) to find out if 5 is greater than 3:

using System;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 5;
            int y = 3;
            Console.WriteLine(x > y); // returns True because 5 is greater than 3
        }
    }
}

//output: True



//  Operator  Name	                    Example	Try it
//  ==	      Equal to	                x == y	
//  !=	      Not equal      	        x != y	
//  >	      Greater than	            x > y	
//  <	      Less than	                x < y	
//  >=	      Greater than or equal to	x >= y	
//  <=	      Less than or equal to	    x <= y


//LOGICAL OPERATORS

//As with comparison operators, you can also test for True or False values with logical operators.

//Logical operators are used to determine the logic between variables or values:



//     Operator   Name	Description	    Example	
//     && 	      Logical and	        Returns True if both statements are true	              x < 5 &&  x < 10	
//     || 	      Logical or	        Returns True if one of the statements is true	          x < 5 || x < 4	
//     !	      Logical not	        Reverse the result, returns False if the result is true	  !(x < 5 && x < 10)




