using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abejo_DastruAct1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // VARIABLE DECLARATIONS
            const int ARRAY_SIZE = 5;  // Array size (between 5-10 as required)
            string[] superheroes = new string[ARRAY_SIZE];  // Array to store superhero names
            string sortChoice;  // Variable to store user's sorting choice
            bool continueProgram = true;

            // DISPLAY HEADER
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("        SUPERHERO ARRAY SORTING PROGRAM");
            Console.ResetColor();
            Console.WriteLine();

            // INPUT PHASE - Collect superhero names from user
            Console.WriteLine($"Please enter {ARRAY_SIZE} Superhero Names:");
            Console.WriteLine();

            for (int i = 0; i < ARRAY_SIZE; i++)
            {
                bool validInput = false;

                // Loop until valid input is received
                while (!validInput)
                {
                    Console.Write($"Superhero #{i + 1}:  ");
                    string input = Console.ReadLine();

                    // VALIDATION - Check for empty or whitespace-only input
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Error: Input cannot be empty.  Please try again.");
                        Console.ResetColor();
                    }
                    else
                    {
                        // Trim whitespace and store the superhero name
                        superheroes[i] = input.Trim();
                        validInput = true;
                    }
                }
            }

            // MAIN PROGRAM LOOP
            while (continueProgram)
            {
                Console.WriteLine();

                // DISPLAY ORIGINAL ARRAY
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("ORIGINAL LIST OF SUPERHEROES:");
                Console.ResetColor();

                for (int i = 0; i < ARRAY_SIZE; i++)
                {
                    Console.WriteLine($"{i + 1}. {superheroes[i]}");
                }

                Console.WriteLine();

                // SORTING CHOICE INPUT
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Choose Sorting Order:");
                Console.ResetColor();
                Console.WriteLine("[A] Ascending Order (A-Z)");
                Console.WriteLine("[D] Descending Order (Z-A)");
                Console.WriteLine();

                bool validChoice = false;

                // Loop until valid sorting choice is received
                while (!validChoice)
                {
                    Console.Write("Your choice (A/D): ");
                    sortChoice = Console.ReadLine().ToUpper().Trim();

                    // VALIDATION - Check for valid sorting choice
                    if (sortChoice == "A" || sortChoice == "D")
                    {
                        validChoice = true;

                        // Create a copy of the array for sorting
                        string[] sortedArray = new string[ARRAY_SIZE];
                        Array.Copy(superheroes, sortedArray, ARRAY_SIZE);

                        // SORTING PROCESS
                        if (sortChoice == "A")
                        {
                            // ASCENDING ORDER (A-Z)
                            Array.Sort(sortedArray);

                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("SORTED LIST (ASCENDING ORDER - A to Z):");
                            Console.ResetColor();

                            for (int i = 0; i < ARRAY_SIZE; i++)
                            {
                                Console.WriteLine($"{i + 1}. {sortedArray[i]}");
                            }
                        }
                        else if (sortChoice == "D")
                        {
                            // DESCENDING ORDER (Z-A)
                            Array.Sort(sortedArray);
                            Array.Reverse(sortedArray);

                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("SORTED LIST (DESCENDING ORDER - Z to A):");
                            Console.ResetColor();

                            for (int i = 0; i < ARRAY_SIZE; i++)
                            {
                                Console.WriteLine($"{i + 1}. {sortedArray[i]}");
                            }
                        }
                    }
                    else
                    {
                        // Invalid choice - display error message
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Error: Invalid choice. Please enter 'A' or 'D'.");
                        Console.ResetColor();
                    }
                }

                Console.WriteLine();

                // ASK IF USER WANTS TO SORT AGAIN
                Console.Write("Would you like to sort again with different order? (Y/N): ");
                string continueChoice = Console.ReadLine().ToUpper().Trim();

                if (continueChoice != "Y")
                {
                    continueProgram = false;
                }
            }

            Console.ReadKey();

        }
    }
}
