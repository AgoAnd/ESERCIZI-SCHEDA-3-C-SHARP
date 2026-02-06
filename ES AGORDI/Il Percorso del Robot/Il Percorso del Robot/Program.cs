using static System.Console;
using System;

namespace Robot;

class Program
{
    static void Main()
    {
        int percorso;
        bool controllo, ok;

        
        do
        {
            WriteLine("Inserisci un percorso:");
            controllo = int.TryParse(ReadLine(), out percorso);
        } while (!controllo || percorso < 10);


        int cifra, vecchia;         // cifra attuale e precedente
        int differenza, vecchiaDiff = 0;
        ok = true;

        // Prende le prime due cifre da destra
        vecchia = percorso % 10;    // cifra più a destra
        percorso /= 10;             //elimina la cifra più a destra
        cifra = percorso % 10;      // seconda cifra da destra
        percorso /= 10;             //elimina la seconda cifra da destra

        // Calcola la prima differenza
        vecchiaDiff = cifra - vecchia;

        // Se le prime due cifre sono uguali, non alterna
        if (vecchiaDiff == 0)
        {
            ok = false;
        }

        while (percorso > 0 && ok)
        {
            vecchia = cifra;
            cifra = percorso % 10;
            percorso /= 10;

            differenza = cifra - vecchia;

            // Se il segno non cambia, non alterna
            if (differenza * vecchiaDiff >= 0)
            {
                ok = false;
            }

            vecchiaDiff = differenza;
        }

        if (ok)
        {
            WriteLine("Strada sicura");
        }
        else
        {
            WriteLine("Non sicura");
        }
    }
}
