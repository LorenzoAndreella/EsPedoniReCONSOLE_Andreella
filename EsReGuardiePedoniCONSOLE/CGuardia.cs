namespace EsReGuardiePedoniCONSOLE;

public class CGuardia : CPersonaggio
{
    private string nome;
    
    public CGuardia(string nom) : base(nom)
    {
    }

    public override void OnAttaccoAlRe(object? sender, EventArgs e)
    {
        Comunica($"La Guardia {Nome} sta difendendo");
    }
}