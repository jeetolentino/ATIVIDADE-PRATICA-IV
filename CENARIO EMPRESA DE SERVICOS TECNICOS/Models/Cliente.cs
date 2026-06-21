namespace ServicosTecnicos.Models;

public class Cliente
{
    public Cliente(string nome, string telefone, string endereco)
    {
        Nome = ValidarCampoObrigatorio(nome, "nome do cliente");
        Telefone = ValidarCampoObrigatorio(telefone, "telefone do cliente");
        Endereco = ValidarCampoObrigatorio(endereco, "endereco do cliente");
    }

    public string Nome { get; }
    public string Telefone { get; }
    public string Endereco { get; }

    private static string ValidarCampoObrigatorio(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException($"Informe o {campo}.");
        }

        return valor.Trim();
    }
}
