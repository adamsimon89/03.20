using ConLeaderBoard.Models;
using System.Diagnostics;

namespace ConLeaderBoard
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LeaderBoard flipper = new LeaderBoard(12);

            flipper.AddResult("Kiss Béla", 145);
            flipper.AddResult("Mákos Álmos", 167);
            flipper.AddResult("Tépett Béla", 34);

            flipper.AddResult("Szabó Éva", 145);
            flipper.AddResult("Best Ádám", 210);
            //flipper.AddResult("Tépett Béla", 134);
            flipper.AddResult("Marok Csilla", 145);
            flipper.AddResult("Nagy Márta", 210);
            flipper.AddResult("Sas Péter", 98);

            flipper.AddResult("1", 105);
            flipper.AddResult("2", 105);
            flipper.AddResult("3", 105);
            flipper.AddResult("4", 105);
            flipper.AddResult("5", 105);

            foreach (var item in flipper.GetBoard())
            {
                Console.WriteLine(item);
            }

            var result = flipper.GetResults(1);
            foreach (var item in result)
            {
                Console.WriteLine($"A keresett játékos: {item.Name}, pontja: {item.Point}, időpontban: {item.Date}");
            }
            Console.WriteLine("A csaló játékos el lett távolítva");
            flipper.RemoveResult("Mákos Álmos");
            foreach (var item in flipper.GetBoard())
            {
                Console.WriteLine(item);
            }
        }

        private static void valasztasMenubol()
        {
            ConsoleKeyInfo bekertBillenytu = Console.ReadKey(true);

            switch (bekertBillenytu.Key)
            {
                case ConsoleKey.F1:
                    {
                        Console.WriteLine("Adja meg a játékos nevét akinek ki szeretné íratni a pontszámát: ");
                        string nev = Console.ReadLine();
                        var result = flipper.GetResults(nev);
                        foreach (var item in result)
                        {
                            Console.WriteLine($"A keresett játékos: {item.Name}, pontja: {item.Point}, időpontban: {item.Date}");
                        }
                    }
                    break;

                case ConsoleKey.F2:
                    {
                        Console.WriteLine("Adja meg a nevét annak a játékosnak akit ki szeretne törölni a listáról: ");
                        string nev = Console.ReadLine();
                        flipper.RemoveResult(nev);
                    }
                    break;

                case ConsoleKey.F3:
                    Console.WriteLine("Adja meg a nevét annak a játékosnak akit hozzá szeretne adni a listához: ");
                    string nev2 = Console.ReadLine();
                    Console.WriteLine("Adja meg a pontszámát annak a játékosnak akit hozzá szeretne adni a listához: ");


                    if (int.TryParse(Console.ReadLine(), out int pont))
                    {
                        flipper.AddResult(nev2, pont);
                    }
                    else
                    {
                        Console.WriteLine("Hiba: Érvénytelen pontszám!");
                    }
                    break;
            }
        }




                case ConsoleKey.F4: flipper.GetBoard(); break;





                case ConsoleKey.Escape: flipper.Reset(); break;






            }
            
        }

        private static void RemoveResults()
        {
            throw new NotImplementedException();
        }
    }
    }
