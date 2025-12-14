namespace ForestaIncantata2
{
    delegate void StampaDelegato(string testo);
    internal class Program
    {
        static ForestaIncantata forestaIncantata;
        static List<string> lines = new();
        static void Main(string[] args)
        {
            forestaIncantata = new(Stampa);

            int vittoria;

            while ((vittoria = forestaIncantata.ControllaVittoria()) == -1)
            {
                int numGiocatore = forestaIncantata.OttieniNumeroGiocatoreAttuale();
                Stampa($"Giocatore {numGiocatore} deve tirare i dadi");
                Console.ReadKey();
                int dado = forestaIncantata.TiraDado();
                Stampa($"Giocatore {numGiocatore} ha tirato i dadi e ha fatto {dado}");
                forestaIncantata.EffettuaTurno(dado);

                AggioraCLI();
            }

            Stampa("HA VINTO GIOCATORE: " + (vittoria + 1));


        }

        static void Stampa(string testo)
        {
            lines.Add(testo);
            AggioraCLI();
        }

        static void AggioraCLI ()
        {
            if (lines.Count > 25)
            {
                lines.RemoveAt(0);
            }

            Console.Clear();

            int p1 = forestaIncantata.OttieniPosGiocatore(0);
            int p2 = forestaIncantata.OttieniPosGiocatore(1);

            for (int i = 0; i < 50; i++)
                Console.Write($"{(p1 == i ? 'A' : ' ')}  ");
            Console.WriteLine();

            for (int i = 0; i < 50; i++)
                Console.Write($"{(p2 == i ? 'B' : ' ')}  ");
            Console.WriteLine();

            for (int i = 0; i < 50; i++)
                Console.Write($"{forestaIncantata.OttieniImmagineCella(i)}  ");
            Console.WriteLine();

            for (int i = 0; i < 50; i++)
            {
                Console.Write($"{i + 1} ");
                if ((i + 1) <= 9)
                    Console.Write(' ');
            }
            Console.WriteLine();

            Console.WriteLine("____________________________________________");
            Console.WriteLine();


            foreach (var line in lines)
            {
                Console.WriteLine(line);
            }
        }
    }
}
