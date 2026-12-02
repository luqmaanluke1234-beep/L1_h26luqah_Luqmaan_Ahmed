
using System; 
namespace Labb1
{
    class Program
    {
        static void Main(string[] args)
        {
            bool running = true;
            
            while (running)
                {
                    Console.Clear();
                    Console.WriteLine("1. Beräkna Wind chill-faktor");
                    Console.WriteLine("2. Avsluta");
                    Console.Write("Välj (1 eller 2):");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.Write("Ange temperatur (°C)");
                            if (!double.TryParse(Console.ReadLine()?.Replace(',', '.'), out double temp))
                        {
                            Console.WriteLine("Felaktig temperatur.");
                            Pause();
                            break;
                        }
                            Console.WriteLine("Ange vindhastigheten i km/h (1) eller m/s (2) ");
                            string unit = Console.ReadLine();

                            double windSpeedKmH = 0;
                            if (unit == "1")
                            {
                                Console.Write("Vindhastighet (km/h):");
                                if (!double.TryParse(Console.ReadLine()?.Replace(',', '.'), out windSpeedKmH)) 
                                {
                                  Console.WriteLine("Felaktiga vindhastighet.");
                                  Pause();
                                  break;
                                }
                            }
                            else if (unit == "2")
                            {
                                Console.Write("Vindhastighet (m/s): ");
                                if (!double.TryParse(Console.ReadLine()?.Replace(',', '.'), out double windSpeedMs))
                                {
                                    Console.WriteLine("Felaktig vindhastighet.");
                                    Pause();
                                    break;
                                }
                                windSpeedKmH = windSpeedMs * 3.6; 
                            }
                            else
                            {
                                Console.WriteLine("Ogiltigt val.");
                                Pause();
                                break;  
                            }
                            double wct = 13.12 + 0.6215 * temp - 11.37 * Math.Pow(windSpeedKmH, 0.16) + 0.3965 * temp * Math.Pow(windSpeedKmH, 0.16);
                            Console.WriteLine($"\nWind chill-faktorn är {wct:F1} grader.");
                            if (wct > -25) Console.WriteLine("Klassificering: Kallt");
                            else if (wct >= -35) Console.WriteLine("Klassificering: Mycket kallt");
                            else if (wct >= -60) Console.WriteLine("Klassificering: Risk för frostskada");
                            else Console.WriteLine("Klassificering: Stor risk för frostskada");
                            Pause();
                            break;
                        case "2":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Ogiltigt val.");
                            Pause();
                            break; 
                    }
                }
        }
        static void Pause()
        {
            Console.WriteLine("\nTryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
        }
    }
}
