using System.Net.Security;

public class Program //class
{
    //Introduction to c#
    //Operators are symbols or keywords that tells a compiler to perform a specific operation on variables , values or object

    private static void Main(string[] args) // entry point
    {
        //Arithmetic operators 



        //CREATE A PLAYER CLASS WITH PROPERTIES FOR NAME(STRING), AGE(INT), AND SCORE(INT)
        //METHODS: DISPLAY INFO() TO PRINT THE PLAYER'S NAME, AGE, AND SCORE
        // LEVEL UP() TO INCREASE THE SCORE BY 10 AND PRINT A MESSAGE
        Player player = new Player(); //create an instance of the Player class
        player.DisplayInfo(); //call the Displayinfo method to display player's information
        player.Levelup(); //call the Levelup method to increase the score by 10 and display the message'
    }

    class Player //class
    {
        string Name = "Victor";
                int Age = 21;
        int Score = 98;
        public void DisplayInfo() //method
        {

            Console.WriteLine(Name);
            Console.WriteLine(Age);
            Console.WriteLine(Score);
        }
        public void Levelup() //method
        {
            Score += 10; //increase score by 10
            Console.WriteLine(Name +"Level Up! New Score: " + Score);

        }
    }

}