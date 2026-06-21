namespace ServicosTecnicos.Services;

public class ManutencaoServico : TipoServico
{
    public ManutencaoServico() : base("Manutencao", 180m)
    {
    }

    public override string Executar()
    {
        return "Diagnosticar problema, trocar ou reparar componentes e testar funcionamento.";
    }
}
