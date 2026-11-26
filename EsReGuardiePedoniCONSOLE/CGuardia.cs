namespace EsReGuardiePedoniCONSOLE;

public class CGuardia
{
    private string nome;

    public string Nome
    {
        get { return nome; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Il nome non può essere nullo o vuoto.");
            }

            nome = value;
        }
    }

    public CGuardia(string nom)
    {
        Nome = nom;
    }

    public void DifendiRe(object? sender, ReAttaccatoEventArgs e)
    {
        e.Risposte.Add($"La Guardia {Nome} sta difendendo");
    }
}