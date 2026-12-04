using System;

namespace LibraryAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {


            /*#region 1
            //Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print the second price (index 1)

            Console.WriteLine(" Q1 ");
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);                       // 40
            #endregion*/

            /*#region 2
            //Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies andshelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0

            Console.WriteLine(" Q2 ");
            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]);                   //1
            #endregion*/

            /*#region 3


            //Write a method called PrintWelcomeMessage that takes no parameters and prints"Welcome to the Library!". Call it from Main.
            Console.WriteLine(" Q3 ");
            PrintWelcomeMessage();
            #endregion*/

            #region 4

            //Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with"Clean Code".
            Console.WriteLine(" Q4 ");
            PrintBookTitle("Clean Code");
            #endregion
            static void PrintBookTitle(string title)
            {
                Console.WriteLine("Book title: " + title);
            }

        }
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
                }
    }
}

