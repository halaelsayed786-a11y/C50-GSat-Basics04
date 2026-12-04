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

            /* #region 4

             //Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with"Clean Code".
             Console.WriteLine(" Q4 ");
             PrintBookTitle("Clean Code");
             #endregion*/

            /*#region 5

            //Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variableint pages = 400; and print pages afterward. What do you expect to see, and why?

            Console.WriteLine(" Q5 ");
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);                           // 400
                                                                // Why: int is a value type. The method receives a COPY of pages,
                                                                // so adding 50 changes only the copy, not the original variable.

            #endregion*/

            #region 6
            //Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call itwith double[] prices = { 25.5, 40.0 }; and print prices[0] afterward. What do you expect tosee, and why?
            Console.WriteLine(" Q6 ");
            double[] discountPrices = { 25.5, 40.0 };
            ApplyDiscount(discountPrices);
            Console.WriteLine(discountPrices[0]);               // 20.5
                                                                // Why: arrays are reference types. The method receives a copy of the REFERENCE (address), but both copies point to the same vaue on the heap
            #endregion
            static void ApplyDiscount(double[] prices)
            {
                prices[0] -= 5;
            }

            static void AddBonusPages(int pages)
            {
                pages += 50;
            }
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

