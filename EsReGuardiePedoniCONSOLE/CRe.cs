namespace EsReGuardiePedoniCONSOLE;

public class CRe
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

    public CRe(string nom)
    {
        Nome = nom;
    }

    public void ReAttaccato(object? sender, ReAttaccatoEventArgs e)
    {
        e.Risposte.Add($"Il Re {Nome} è sotto attacco");
    }

}