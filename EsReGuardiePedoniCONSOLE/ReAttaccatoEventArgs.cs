namespace EsReGuardiePedoniCONSOLE;

public class ReAttaccatoEventArgs : EventArgs
{
    public string NomeRe { get; set; }
    public List<string> Risposte { get; }
    
    public ReAttaccatoEventArgs(string nomeRe)
    {
        NomeRe = nomeRe;
        Risposte = new List<string>();
    }
}