namespace GeradorDocumentos;

public class Contato
{
    public string Nome { get; set; } = string.Empty;
    public string Empresa { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime Vencimento { get; set; }
}
