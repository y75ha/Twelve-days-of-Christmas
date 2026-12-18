

using System.Runtime.CompilerServices;

namespace TwelveDaysTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] gifts = { "partridge in a pear tree", "turtle doves", "French hens", "calling birds", "gold rings", "geese a-laying", "swans a-swimming", "maids a-milking", "ladies dancing", "lords a-leaping", "pipers piping", "drummers drumming" };
            int day = 3;
            Console.WriteLine($"On the {day}rd day of Christmas my true love sent to me {day} {gifts[day - 1]}");
            Console.WriteLine("What day is it?");
            int dayhere = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("On this day of christmas, you recieved ");
            int dayIteration = dayhere;
            while (dayIteration != 1)
            {
                Console.Write(gifts[dayIteration - 1] + ", ");
                dayIteration = dayIteration - 1;
            }
            Console.Write(".");
            day = 1;
            dayIteration = day;
            string part = "th";
            while (day != 13)
            {
                if (day == 1)
                {
                    part = "st";
                }
                if (day == 2)
                {
                    part = "nd";
                }
                if (day == 3)
                {
                    part = "rd";
                }
                if (day != 1 || day != 2 || day != 3)
                {
                    part = "th";
                }
                Console.WriteLine($"On the {day}" + part + " " + $"day of Christmas my true love sent to me {day} {gifts[day - 1]}");
                Console.Write(" ");
                while (dayIteration != 1)
                {
                    Console.Write(dayIteration + " " + gifts[dayIteration - 1] + ", ");
                    Console.WriteLine(" ");
                    dayIteration -= 1;
                }
                if (day != 1)
                {
                    Console.WriteLine("And a partridge in a pear tree.");
                }
                dayIteration = day;
                day += 1;
            }
            Console.WriteLine(" ");
            Console.WriteLine(" ");
            int currentDay = 1;
            int points = 0;
            int CorrectIteration = 0;
            while (CorrectIteration != 13)
            {
                Random rand = new Random();
                currentDay = rand.Next(1, 12);
                Console.WriteLine("The gift of this day is " + gifts[currentDay - 1]);
                Console.WriteLine("What day would you like to guess?");
                int userGuess = Convert.ToInt32(Console.ReadLine());
                int attemptNumber = 1;
                while (userGuess != currentDay)
                {
                    Console.WriteLine("You guessed wrong....");
                    Console.WriteLine("What do you want to guess?");
                    userGuess = Convert.ToInt32(Console.ReadLine());
                    attemptNumber += 1;
                }
                Console.WriteLine("You are correct!");
                if (attemptNumber == 1)
                {
                    points += 2;
                }
                else if (attemptNumber == 2)
                {
                    points += 1;
                }
                else
                {
                    points += 0;
                }
                CorrectIteration += 1;
            }
            Console.WriteLine("Your final point score was " + points + " points.");
            //For a given input n, output the gift given on that day
            //For a given input n, output all the gifts for a given day
            //E.g.
            //on the 3rd day of Christmas my true love sent to me
            //3 French Hens
            //2 Turtle Doves
            //And a partridge in a pear tree
            //Create the full lyrics from the 1st day to the 12th and output them on screen


            // Extension
            //Create a game so that the program asks the user which day a given gift is from and keep going until all the correct presents have been guessed
            //Create a scoring system so that if the person guesses all right first time, they get a perfect score, but it penalises them each time they get a guess wrong
            //Adapt your program so that the user has a choice at the start of which task they would like to do


        }
    }
}
