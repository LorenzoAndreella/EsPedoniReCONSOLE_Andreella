namespace EsReGuardiePedoniCONSOLE;

public abstract class CPersonaggio
{
    private string nome = "";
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

    public event EventHandler<string>? Messaggio;

    protected CPersonaggio(string nom)
    {
        Nome = nom;
    }
    
    protected void Comunica(string frase)
    {
        Messaggio?.Invoke(this, frase);
    }

    public abstract void OnAttaccoAlRe(object? sender, EventArgs e);
    
    public virtual void OnCattura(object? sender, string nome)
    {
        if (!nome.Equals(Nome, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (sender is CGestionale gestionale)
        {
            gestionale.AttaccoAlRe -= OnAttaccoAlRe;
            gestionale.Cattura -= OnCattura;
        }
    }
}
