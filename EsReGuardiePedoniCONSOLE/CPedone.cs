namespace EsReGuardiePedoniCONSOLE;

public class CPedone : CPersonaggio
{
    public CPedone(string nom) : base(nom)
    {
    }

    public override void OnAttaccoAlRe(object? sender, EventArgs e)
    {
        Comunica($"Il Pedone {Nome} si sta preparando.");
    }
   
}