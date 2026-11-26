namespace EsReGuardiePedoniCONSOLE;

public class CPedone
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

    public CPedone(string nom)
    {
        Nome = nom;
    }

    public void DifendiRe(object? sender, ReAttaccatoEventArgs e)
    {
        string mess = $"Il Pedone {Nome} si sta preparando.";
        e.Risposte.Add(mess);
    }
}