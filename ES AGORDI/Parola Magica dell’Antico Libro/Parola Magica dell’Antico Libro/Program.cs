using static System.Console;
using System;

class Program
{
    static void Main()
    {
        string parola;
        bool ok;

        // Chiede una parola valida (non vuota)
        do
        {
            WriteLine("Inserisci una parola:");
            parola = ReadLine();
            ok = parola.Length > 0;  // controllo semplice: almeno 1 carattere
        } while (!ok);


        // Vocali da controllare
        bool a = false, e = false, i = false, o = false, u = false;

        // controllo la presenza di vocali
        parola = parola.ToLower(); //trasforma in minuscolo
        for (int k = 0; k < parola.Length; k++)
        {
            char c = parola[k];
            if (c == 'a') a = true;
            else if (c == 'e') e = true;
            else if (c == 'i') i = true;
            else if (c == 'o') o = true;
            else if (c == 'u') u = true;
        }


        // Conta quante vocali diverse ci sono
        int conta = 0;
        if (a) conta++;
        if (e) conta++;
        if (i) conta++;
        if (o) conta++;
        if (u) conta++;

        // Verifica se almeno 4 vocali diverse
        if (conta >= 4)
        {
            WriteLine("Parola magica");
        }
        else
        {
            WriteLine("Parola NON magica");
        }
    }
}
