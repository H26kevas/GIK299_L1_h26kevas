namespace GIK299_L1_h26kevas;

class Program
{
    public Program()
    {
    }

    static void Main(string[] args)
    {
        // Styr om programmet ska fortsätta visa menyn
        bool fortsätt = true;
        while (fortsätt)
        {
            Console.WriteLine("1. Beräkna vindavkylning");
            Console.WriteLine("2. Avsluta");
            Console.WriteLine("Välj ett alternativ:");
            
            string val = Console.ReadLine();
            switch (val)
            {
                case "1":

                    Console.Write("Ange temperaturen i Celsius: ");
                    string temperaturInput = Console.ReadLine();
                    if (!double.TryParse(temperaturInput, out double temperatur))
                    {
                        Console.WriteLine("Ogiltig temperatur. Försök igen.");
                        break;
                    }
                    Console.Write("Ange vindhastigheten: ");
                    string vindinput = Console.ReadLine();

                    if (!double.TryParse(vindinput, out double vind))
                    {
                        Console.WriteLine("Ogiltig vindhastighet. Försök igen.");
                        break;
                    }
                    Console.Write("Ange vindhastighetens enhet (km/h eller m/s): ");
                    string enhetInput = Console.ReadLine();
                    if (enhetInput == "m/s")
                    {
                        // Omvandlar vindhastigheten från m/s till km/h
                        vind = vind * 3.6;
                    }
                    else if (enhetInput == "km/h")
                    {
                        Console.WriteLine("Vindhastigheten är redan i Km/h");
                    }
                    else
                    {
                        Console.WriteLine("Felaktig enhet");
                        break;
                    } 
                    /*
                     DEBUG (del 2):
                    Breakpoint: Jag satte en breakpoint på raden där vindavkylningen beräknas.

                    Testvärden: Temperaturen var -20 grader och vindhastigheten var 13 km/h.

                    Locals/Watch före F10: Jag kunde se att temperatur var -20, vind var 13 och vindavkylning var 0.

                    Efter F10: Vindavkylningen beräknades till ungefär -28,4 grader.

                    Reflektion: Debuggern hjälpte mig med att se hur variablernas värden förändrades och förstå hur beräkningen utfördes steg för steg.
                    */
                    // Beräknar Wind Chill Temperature (WCT)
                    double vindavkylning = 13.12 + 0.6215 * temperatur
                                           - 11.37 * Math.Pow(vind, 0.16)
                                           + 0.3965 * temperatur * Math.Pow(vind, 0.16);
                    Console.WriteLine("Wind chill-faktorn är " + vindavkylning.ToString("F1") + " grader.");
                    if (vindavkylning > -25)
                    {
                        Console.WriteLine("Kallt");
                    }
                    else if (vindavkylning >= -35)
                    {
                        Console.WriteLine("Mycket Kallt");
                    }
                    else if (vindavkylning >= -60)
                    {
                        Console.WriteLine("Risk för frostskada");
                    }
                    else
                    {
                        Console.WriteLine("Stor risk för frostskada");
                    }

                    break;

            case "2":
            fortsätt = false;
            Console.WriteLine("Programmet avslutas");
            break;
            
            
        default:
            Console.WriteLine("Ogiltigt val");
            break;
        }
        }
    }
}

