using System;
class Program
{
    static void Main()
    {
        int numero;
        bool verifica;
       
        int somma = 0;
        int prodotto = 1;
        int numt = numero;


        verifica = int.TryParse(Console.ReadLine(), out numero);
        while (!verifica || numero < 10)
        {
            Console.WriteLine("Inserisci un numero intero con almeno 2 cifre.");
        }


        //sommo e faccio il prodotto di tutte le cifre
        while (numt > 0)
        {
            int cifra = numt % 10;
            somma += cifra;
            prodotto *= cifra;
            numt /= 10;
        }

        if (somma % 3 == 0 && prodotto % 2 == 0)
        {
            Console.WriteLine("Codice valido");
        }
        else
        {
            Console.WriteLine("Codice NON valido");
        }
    }
}
