using System.Collections.ObjectModel;

namespace EsReGuardiePedoniCONSOLE;

internal class Program
{
    static CGestionale gestionale = new CGestionale();
    static ObservableCollection<CPersonaggio> personaggi = new ObservableCollection<CPersonaggio>();

    static void Main(string[] args)
    {
        try
        {
            gestionale.LeggiInput();
            
            gestionale.Cattura += OnCattura;

            Arruola(new CRe(gestionale.NomeRe));

            foreach (string nome in gestionale.NomiGuardie)
            {
                Arruola(new CGuardia(nome));
            }

            foreach (string nome in gestionale.NomiPedoni)
            {
                Arruola(new CPedone(nome));
            }

            Console.WriteLine("REGNO DI ASTERION\n");
            
            Console.WriteLine($"Re: {gestionale.NomeRe}");

            Console.WriteLine("\nGuardie:");
            foreach (CGuardia guardia in personaggi.OfType<CGuardia>())
            {
                Console.WriteLine($"- {guardia.Nome}");
            }

            Console.WriteLine("\nPedoni:");
            foreach (CPedone pedone in personaggi.OfType<CPedone>())
            {
                Console.WriteLine($"- {pedone.Nome}");
            }
            
            Console.WriteLine("\nELENCO COMANDI");

            for (int i = 0; i < gestionale.Comandi.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {gestionale.Comandi[i]}");
            }

            Console.WriteLine("\nPremi INVIO per eseguire il comando successivo.");

            int registroStampato = 0;

            while (!gestionale.Terminata)
            {
                Console.WriteLine("\nPremi INVIO per continuare");
                Console.ReadLine();

                gestionale.Avanza();
                
                while (registroStampato < gestionale.Registro.Count)
                {
                    Console.WriteLine(gestionale.Registro[registroStampato]);
                    registroStampato++;
                }

                Console.WriteLine("\nPERSONAGGI RIMASTI");

                Console.WriteLine("Guardie:");
                foreach (CGuardia guardia in personaggi.OfType<CGuardia>())
                {
                    Console.WriteLine(guardia.Nome);
                }

                Console.WriteLine("Pedoni:");
                foreach (CPedone pedone in personaggi.OfType<CPedone>())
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
    static void Arruola(CPersonaggio persona)
    {
        personaggi.Add(persona);
        persona.Messaggio += OnMessaggio;                
        gestionale.AttaccoAlRe += persona.OnAttaccoAlRe;  
        gestionale.Cattura += persona.OnCattura;       
    }

    static void OnMessaggio(object? sender, string frase)
    {
        gestionale.Registro.Add(frase);

        if (sender is CRe)
        {
            gestionale.ScriviOutput(frase);
        }
    }
    static void OnCattura(object? sender, string nome)
    {
        for (int i = 0; i < personaggi.Count; i++)
        {
            CPersonaggio personaggio = personaggi[i];

            if (personaggio.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase))
            {
                if (personaggio is CGuardia)
                {
                    personaggi.Remove(personaggio);
                    gestionale.Registro.Add($"La Guardia {nome} è stata catturata.");
                    return;
                }

                if (personaggio is CPedone)
                {
                    personaggi.Remove(personaggio);
                    gestionale.Registro.Add($"Il Pedone {nome} è stato catturato.");
                    return;
                }
            }
        }

        gestionale.Registro.Add("Comando non valido");
    }
}