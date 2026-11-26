namespace EsReGuardiePedoniCONSOLE;

public class CRe : CPersonaggio
{
 public CRe(string nom) : base(nom)
    {
    }

    public override void OnAttaccoAlRe(object? sender, EventArgs e)
    {
        Comunica($"Il Re {Nome} è sotto attacco");
    }

    public override void OnCattura(object? sender, string nome)
    {
    }
}