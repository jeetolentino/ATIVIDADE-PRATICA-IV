using ServicosTecnicos.Services;

namespace ServicosTecnicos.Models;

public class OrdemServico
{
    public OrdemServico(int clienteId, string descricao, TipoServico tipoServico)
    {
        ClienteId = clienteId;
        Descricao = descricao;
        TipoServico = tipoServico;
        DataAbertura = DateTime.Now;
        Status = StatusOrdemServico.Aberta;
    }

    public int ClienteId { get; }
    public int? TecnicoId { get; private set; }
    public string Descricao { get; }
    public TipoServico TipoServico { get; }
    public DateTime DataAbertura { get; }
    public StatusOrdemServico Status { get; private set; }
    public decimal ValorFinal { get; private set; }

    public string Executar(int tecnicoId)
    {
        TecnicoId = tecnicoId;
        Status = StatusOrdemServico.EmExecucao;
        return TipoServico.Executar();
    }

    public decimal Finalizar()
    {
        Status = StatusOrdemServico.Finalizada;
        ValorFinal = TipoServico.CalcularValorFinal();
        return ValorFinal;
    }
}
