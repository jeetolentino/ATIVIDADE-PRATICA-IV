namespace ServicosTecnicos.Services;

public class InstalacaoServico : TipoServico
{
    public InstalacaoServico() : base("Instalacao", 250m)
    {
    }

    public override string Executar()
    {
        return "Preparar local, instalar equipamento, configurar e orientar o cliente.";
    }
}
