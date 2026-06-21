namespace ServicosTecnicos.Models;

public class Tecnico
{
    public Tecnico(string nome, string especialidade)
    {
        Nome = ValidarCampoObrigatorio(nome, "nome do tecnico");
        Especialidade = ValidarCampoObrigatorio(especialidade, "especialidade do tecnico");
    }

    public string Nome { get; }
    public string Especialidade { get; }

    private static string ValidarCampoObrigatorio(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException($"Informe o {campo}.");
        }

        return valor.Trim();
    }
}
