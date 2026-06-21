namespace ServicosTecnicos.Services;

public static class TipoServicoFactory
{
    public static TipoServico Criar(string tipo)
    {
        return tipo switch
        {
            "Manutencao" => new ManutencaoServico(),
            "Instalacao" => new InstalacaoServico(),
            "Suporte" => new SuporteServico(),
            _ => throw new ArgumentException("Tipo de servico invalido.")
        };
    }
}
