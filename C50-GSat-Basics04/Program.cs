using System;
using System.Diagnostics;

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

            /*#region 6
            //Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call itwith double[] prices = { 25.5, 40.0 }; and print prices[0] afterward. What do you expect tosee, and why?
            Console.WriteLine(" Q6 ");
            double[] discountPrices = { 25.5, 40.0 };
            ApplyDiscount(discountPrices);
            Console.WriteLine(discountPrices[0]);               // 20.5
                                                                // Why: arrays are reference types. The method receives a copy of the REFERENCE (address), but both copies point to the same vaue on the heap
            #endregion*/
            /*#region 7
            //ewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.Call it and print pages afterward. How is the result different from question 5?
            Console.WriteLine(" Q7 ");
            int pages2 = 400;
            AddBonusPagesByRef(ref pages2);
            Console.WriteLine(pages2);                          // 450
                                                                // Difference from Q5: with ref the method works on the ORIGINAL variable , so the change persists (450 instead of 400).
            #endregion*/

            /*#region 8
            //Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with anew array { 10.0, 12.5, 15.0 }. Call it with your prices array and print prices.Lengthafterward.
            Console.WriteLine(" Q8 ");
            double[] prices = { 25.5, 40.0, 33.75 };
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);                   // 3
            // prices originally had 3 items too, so Length is 3 either way.
          
            #endregion*/

            /*#region 9
            //Write a method bool TryGetPrice(string title, out double price) that returns true and setsprice to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0. Call it and print the price if found
            //Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.Callit once with only a title, and once passing both a title and pages.

                        Console.WriteLine(" Q9 ");
            if (TryGetPrice("Clean Code", out double foundPrice))
            {
                Console.WriteLine(foundPrice);                  // 25.5
            }
            if (!TryGetPrice("Unknown Book", out double missingPrice))
            {
                Console.WriteLine($"Not found, price = {missingPrice}"); // price = 0
            }
            PrintBookInfo("Clean Code");                        // pages defaults to 300
            PrintBookInfo("Clean Code", 464);*//*
            #endregion*/

            /*#region 10
            //Using the PrintBookInfo method from the question above, call it by naming theparameters, passing pages before title.
            Console.WriteLine(" Q10 ");
            PrintBookInfo(pages: 464, title: "Clean Code");

            #endregion*/

            #region 11

            //Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.Call it with three book titles.

            Console.WriteLine(" Q11 ");
            PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
            #endregion
            static void PrintAllTitles(params string[] titles)
            {
                foreach (string title in titles)
                {
                    Console.WriteLine(title);
                }
            }
            static void PrintBookInfo(string title, int pages = 300)
            {
                Console.WriteLine($"Title: {title}, Pages: {pages}");
            }
            static bool TryGetPrice(string title, out double price)
            {
                if (title == "Clean Code")
                {
                    price = 25.5;
                    return true;
                }

                price = 0;
                return false;
            }

            static void ReplaceArray(ref double[] prices)
            {
                prices = new double[] { 10.0, 12.5, 15.0 };
            }
            static void AddBonusPagesByRef(ref int pages)
            {
                pages += 50;
            }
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

