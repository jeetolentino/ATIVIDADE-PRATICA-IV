namespace ServicosTecnicos.Services;

public abstract class TipoServico
{
    protected TipoServico(string nome, decimal precoBase)
    {
        Nome = nome;
        PrecoBase = precoBase;
    }

    public string Nome { get; }
    public decimal PrecoBase { get; }

    public abstract string Executar();

    public virtual decimal CalcularValorFinal()
    {
        return PrecoBase;
    }
}
