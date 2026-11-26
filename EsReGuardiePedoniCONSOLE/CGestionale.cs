using System.Collections.ObjectModel;

namespace EsReGuardiePedoniCONSOLE;

public class CGestionale
{
    //evento
    public event EventHandler<ReAttaccatoEventArgs>? ReAttaccato;

    //personaggi
    public CRe Re { get; set; }

    public ObservableCollection<CGuardia> Guardie { get; }
    public ObservableCollection<CPedone> Pedoni { get; }

    //input e output
    public ObservableCollection<string> Registro { get; }
    public List<string> Comandi { get; }
    public bool Terminata { get; set; } = false;

    private List<string> nomiUsati;
    private int comando = 0;

    private string nomeFileInput = "input.txt";
    private string nomeFileOutput = "output.txt";

    //costruttore
    public CGestionale()
    {
        Guardie = new ObservableCollection<CGuardia>();
        Pedoni = new ObservableCollection<CPedone>();
        Registro = new ObservableCollection<string>();
        Comandi = new List<string>();
        nomiUsati = new List<string>();
    }

    protected virtual void OnReAttaccato(ReAttaccatoEventArgs e)
    {
        ReAttaccato?.Invoke(this, e);
    }

    //input

    public void ControllaNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Il nome non può essere nullo o vuoto.");
        }

        nome = nome.Trim();
        
        if (nomiUsati.Contains(nome))
        {
            throw new ArgumentException($"Il nome '{nome}' è già stato utilizzato.");
        }

        nomiUsati.Add(nome);
    }
    public void AggiungiRe(string nome)
    {
        ControllaNome(nome);
        Re = new CRe(nome);
        ReAttaccato += Re.ReAttaccato;
    }
    public void AggiungiGuardia(string nome)
    {
        ControllaNome(nome);
        CGuardia guardia = new CGuardia(nome);
        Guardie.Add(guardia);
        ReAttaccato += guardia.DifendiRe;
    }

    public void AggiungiPedone(string nome)
    {
        ControllaNome(nome);
        CPedone pedone = new CPedone(nome);
        Pedoni.Add(pedone);
        ReAttaccato += pedone.DifendiRe;
    }
    public void LeggiInput()
    {
        if (!File.Exists(nomeFileInput))
        {
            throw new ArgumentException("File non trovato: " + nomeFileInput);
        }

        nomiUsati.Clear();
        string[] righe = File.ReadAllLines(nomeFileInput);

        if (righe.Length < 3)
        {
            throw new ArgumentException("Il file di input deve contenere almeno 3 righe (re, guardie, pedoni).");
        }

        ReAttaccato = null;

        Guardie.Clear();
        Pedoni.Clear();
        Registro.Clear();
        Comandi.Clear();

        comando = 0;
        Terminata = false;

        File.WriteAllText(nomeFileOutput, "");

        AggiungiRe(righe[0].Trim());
        
        string[] nomiGuardie = righe[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string nome in nomiGuardie)
        {
           AggiungiGuardia(nome);
        }

        string[] nomiPedoni = righe[2].Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string nome in nomiPedoni)
        {
            AggiungiPedone(nome);
        }

        // leggi comandi
        bool trovatoEnd = false;

        for (int i = 3; i < righe.Length; i++)
        {
            string comandoCorrente = righe[i].Trim();

            if (string.IsNullOrWhiteSpace(comandoCorrente))
            {
                continue;
            }

            Comandi.Add(comandoCorrente);

            if (comandoCorrente.Equals("End", StringComparison.OrdinalIgnoreCase))
            {
                trovatoEnd = true;
                break;
            }

            if (Comandi.Count > 100)
            {
                throw new ArgumentException("Il file di input consente massimo 100 comandi.");
            }
        }

        if (!trovatoEnd)
        {
            throw new ArgumentException(
                "Il file di input deve contenere il comando 'End' per terminare la simulazione.");
        }
    }

    //attacco al re

    public List<string> AttaccoRe(string NomeRe)
    {
        ReAttaccatoEventArgs args = new ReAttaccatoEventArgs(NomeRe);
        OnReAttaccato(args);

        return args.Risposte;
    }

    //avanza di un comando

    public void Avanza()
    {
        if (Terminata || comando >= Comandi.Count)
        {
            return;
        }

        string comandoCorrente = Comandi[comando];
        comando++;
        Registro.Add("> " + comandoCorrente);

        if (comandoCorrente.Equals("End", StringComparison.OrdinalIgnoreCase))
        {
            Terminata = true;
            Registro.Add("Simulazione terminata.");
            return;
        }

        if (comandoCorrente.Equals("Attacca Re", StringComparison.OrdinalIgnoreCase))
        {
            EseguiAttacco();
            return;
        }

        if (comandoCorrente.StartsWith("Cattura ", StringComparison.OrdinalIgnoreCase))
        {
            string nome = comandoCorrente.Substring(8).Trim();

            if (nome.Length > 0)
            {
                EseguiCattura(nome);
            }
            else
            {
                Registro.Add("Comando Cattura non valido: manca il nome del personaggio.");
            }

            return;
        }

        Registro.Add("Comando non valido");
    }

    public void EseguiAttacco()
    {
        if (Re == null)
        {
            throw new ArgumentException("Il Re non è stato trovato.");
        }

        List<string> risposte = AttaccoRe(Re.Nome);

        if (risposte.Count > 0)
        {
            File.AppendAllText(nomeFileOutput, risposte[0] + Environment.NewLine);
        }

        foreach (string risposta in risposte)
        {
            Registro.Add(risposta);
        }
    }

    public void EseguiCattura(string nome)
    {
        for (int i = 0; i < Guardie.Count; i++)
        {
            if (Guardie[i].Nome.Equals(nome, StringComparison.OrdinalIgnoreCase))
            {
                CGuardia guardia = Guardie[i];
                ReAttaccato -= guardia.DifendiRe;
                Guardie.Remove(guardia);
                nomiUsati.Remove(guardia.Nome);

                Registro.Add($"La Guardia {nome} è stata catturata.");
                return;
            }
        }

        for (int i = 0; i < Pedoni.Count; i++)
        {
            if (Pedoni[i].Nome.Equals(nome, StringComparison.OrdinalIgnoreCase))
            {
                CPedone pedone = Pedoni[i];
                ReAttaccato -= pedone.DifendiRe;
                Pedoni.Remove(pedone);
                nomiUsati.Remove(pedone.Nome);
                Registro.Add($"Il Pedone {nome} è stato catturato.");
                return;
            }
        }

        Registro.Add("Comando non valido");
    }
}