
using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int attemptNum = 0;

            while (true)
            {
                if (attemptNum != 0)
                {
                    Console.WriteLine("Skriv stop för att sluta spela annars tryck enter för att spela igen ");
                    string? answer = Console.ReadLine();
                    if (answer == "stop")
                        break;

                }
                int difficulty = ChooseDifficulty();


                var random = new Random();

                int randomNumberMax = 15 * difficulty;
                int generatedNum = random.Next(1, randomNumberMax);

                int guessNumber = 0;
                int maxGuesses = 10 - difficulty;
                bool winner = false;

                Console.WriteLine($"Välkommen! Jag tänker på ett nummer mellan 1-{randomNumberMax}. Kan du gissa vilket? Du får {maxGuesses} försök.");
                while (guessNumber < maxGuesses)
                {
                    if (PlayGame(difficulty, generatedNum))
                    {
                        winner = true;
                        break;
                    }
                    else
                    {
                        guessNumber++;
                        Console.WriteLine(maxGuesses - guessNumber + " gissningar kvar");
                    }

                }
                if (winner)
                    Console.WriteLine("WINNER!");
                else
                {
                    Console.WriteLine("Fölust :( Nummeret var:");
                    Console.WriteLine(generatedNum);
                }
                attemptNum++;
            }
        }

        private static bool PlayGame(int difficulty, int targetNumber)
        {
            while (true)
            {
                string? currentGuess = Console.ReadLine();
                if (int.TryParse(currentGuess, out int guessNum))
                {
                    int howClose = Math.Abs(targetNumber - guessNum);
                    if (guessNum > targetNumber)
                    {
                        GiveRandomResponseHigher(true);
                        if (howClose < 3)
                        {
                            Console.WriteLine("Men det är riktigt nära!");
                        }
                        else if (howClose < 7)
                        {
                            Console.WriteLine("Det närmar sig!");
                        }
                        return false;
                    }
                    else if (guessNum < targetNumber)
                    {
                        GiveRandomResponseHigher(false);
                        if (howClose < 3)
                        {
                            Console.WriteLine("Men det är riktigt nära!");
                        }
                        else if (howClose < 7)
                        {
                            Console.WriteLine("Det närmar sig!");
                        }
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    Console.WriteLine("Du måste skriva ett nummer");
                }
            }
        }

        private static void GiveRandomResponseHigher(bool higherThanRandomNum)
        {
            var random = new Random();
            int number = random.Next(1, 3);
            if (higherThanRandomNum)
            {
                if (number == 1)
                    Console.WriteLine("Detta nummeret var för högt!");
                else if (number == 2)
                    Console.WriteLine("Oj! för högt");
                else
                    Console.WriteLine("Nej! för högt");
            }
            else
            {
                if (number == 1)
                    Console.WriteLine("Detta nummeret var för lågt!");
                else if (number == 2)
                    Console.WriteLine("Oj! för lågt");
                else
                    Console.WriteLine("Nej! för lågt");
            }
        }

        private static int ChooseDifficulty()
        {
            while (true)
            {
                Console.WriteLine("Välj svårhetsgrad 1- 5 (5 är svårast)");
                string? result = Console.ReadLine();
                if (int.TryParse(result, out int difficulty))
                {
                    if (difficulty > 0 && difficulty < 6)
                        return difficulty;
                }
                else
                {
                    Console.WriteLine("Du måste skriva 1,2,3,4 eller 5");
                }
            }
        }

    }
}