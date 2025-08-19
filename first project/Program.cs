using System.Net.Security;

public class Program //class
{
    //Introduction to c#
    //Operators are symbols or keywords that tells a compiler to perform a specific operation on variables , values or object

    private static void Main(string[] args) // entry point
    {
        Multiplicationtable multiplicationtable = new Multiplicationtable(); //object
        multiplicationtable.multiplicationtable(); //method call

        multiplicationTable(); //method call
    }

    public static void multiplicationTable()

    {
        int d = 10; //variable declaration and initialization
        Console.WriteLine("Multiplication table of 10");
        Console.WriteLine(d * 1);
        Console.WriteLine(d * 2);
        Console.WriteLine(d * 3);
        Console.WriteLine(d * 4);
        Console.WriteLine(d * 5);
        Console.WriteLine(d * 6);//create a student report card that has properties name, subject score and grade
                                 //create a method that displays the student previous information having the subject to be mathematics, the score 45 and the grade D
                                 //create a method that displays the student current score in mathematics by increasing the score by 40
    }
    class Multiplicationtable
    //class
    {
        int d = 10;
            public void multiplicationtable()

        {
            Console.WriteLine("Multiplication table of 10");
            Console.WriteLine(d * 1);
            Console.WriteLine(d * 2);
            Console.WriteLine(d * 3);
            Console.WriteLine(d * 4);
            Console.WriteLine(d * 5);
            Console.WriteLine(d * 6);
        }
    }

}