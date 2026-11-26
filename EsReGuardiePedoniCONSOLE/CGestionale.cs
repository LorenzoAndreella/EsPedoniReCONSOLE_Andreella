using System.Collections.ObjectModel;

namespace EsReGuardiePedoniCONSOLE;

public class CGestionale
{
    public event EventHandler? AttaccoAlRe;
    public event EventHandler<string>? Cattura;   
    
    public string NomeRe { get; private set; } = "";
    public List<string> NomiGuardie { get; }
    public List<string> NomiPedoni { get; }
    
    public ObservableCollection<string> Registro { get; }
    public List<string> Comandi { get; }
    public bool Terminata { get; set; } = false;

    private List<string> nomiUsati;
    private int comando = 0;

    private string nomeFileInput = "input.txt";
    private string nomeFileOutput = "output.txt";
    public CGestionale()
    {
        NomiGuardie = new List<string>();
        NomiPedoni = new List<string>();
        Registro = new ObservableCollection<string>();
        Comandi = new List<string>();
        nomiUsati = new List<string>();
    }
    
    public void ControllaNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Il nome non può essere nullo o vuoto.");
        }

        nome = nome.Trim();

        if (nomiUsati.Contains(nome, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Il nome '{nome}' è già stato utilizzato.");
        }

        nomiUsati.Add(nome);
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

        AttaccoAlRe = null;
        Cattura = null;

        NomiGuardie.Clear();
        NomiPedoni.Clear();
        Registro.Clear();
        Comandi.Clear();

        comando = 0;
        Terminata = false;

        File.WriteAllText(nomeFileOutput, "");

        NomeRe = righe[0].Trim();
        ControllaNome(NomeRe);

        string[] nomiGuardie = righe[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string nome in nomiGuardie)
        {
            ControllaNome(nome);
            NomiGuardie.Add(nome);
        }

        string[] nomiPedoni = righe[2].Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string nome in nomiPedoni)
        {
            ControllaNome(nome);
            NomiPedoni.Add(nome);
        }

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
    
    public void ScriviOutput(string frase)
    {
        File.AppendAllText(nomeFileOutput, frase + Environment.NewLine);
    }
    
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
            AttaccoAlRe?.Invoke(this, EventArgs.Empty);
            return;
        }

        if (comandoCorrente.StartsWith("Cattura ", StringComparison.OrdinalIgnoreCase))
        {
            string nome = comandoCorrente.Substring(8).Trim();

            if (nome.Length > 0)
            {
                Cattura?.Invoke(this, nome);
            }
            else
            {
                Registro.Add("Comando Cattura non valido: manca il nome del personaggio.");
            }

            return;
        }

        Registro.Add("Comando non valido");
    }
}