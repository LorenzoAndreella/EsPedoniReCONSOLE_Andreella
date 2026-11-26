using EsReGuardiePedoniCONSOLE;

namespace EsReGuardiePedoniCONSOLE;

internal class Program
{
    static void Main(string[] args)
    {
        CGestionale gestionale = new CGestionale();

        try
        {
            // Caricamento del file
            gestionale.LeggiInput();

            Console.WriteLine("REGNO DI ASTERION\n");

            // Mostra personaggi
            Console.WriteLine($"Re: {gestionale.Re.Nome}");

            Console.WriteLine("\nGuardie:");
            foreach (CGuardia guardia in gestionale.Guardie)
            {
                Console.WriteLine($"- {guardia.Nome}");
            }

            Console.WriteLine("\nPedoni:");
            foreach (CPedone pedone in gestionale.Pedoni)
            {
                Console.WriteLine($"- {pedone.Nome}");
            }

            // Mostra comandi
            Console.WriteLine("\nELENCO COMANDI");

            for (int i = 0; i < gestionale.Comandi.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {gestionale.Comandi[i]}");
            }

            Console.WriteLine("\nPremi INVIO per eseguire il comando successivo.");

            int registroStampato = 0;

            // Esecuzione comandi
            while (!gestionale.Terminata)
            {
                Console.WriteLine("\nPremi INVIO per continuare");
                Console.ReadLine();

                gestionale.Avanza();

                // Mostra solo le nuove righe del registro
                while (registroStampato < gestionale.Registro.Count)
                {
                    Console.WriteLine(gestionale.Registro[registroStampato]);
                    registroStampato++;
                }

                // Mostra personaggi ancora presenti
                Console.WriteLine("\nPERSONAGGI RIMASTI");

                Console.WriteLine("Guardie:");
                foreach (CGuardia guardia in gestionale.Guardie)
                {
                    Console.WriteLine(guardia.Nome);
                }

                Console.WriteLine("Pedoni:");
                foreach (CPedone pedone in gestionale.Pedoni)
                {
                    Console.WriteLine(pedone.Nome);
                }
            }

            Console.WriteLine("\nFINE SIMULAZIONE");
           
        }
        catch (Exception ex)
        {
            Console.WriteLine("Errore: " + ex.Message);
        }
        
    }
}
