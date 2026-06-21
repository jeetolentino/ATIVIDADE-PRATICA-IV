namespace ServicosTecnicos.Services;

public class SuporteServico : TipoServico
{
    public SuporteServico() : base("Suporte", 120m)
    {
    }

    public override string Executar()
    {
        return "Atender solicitacao, orientar usuario e validar resolucao.";
    }
}
