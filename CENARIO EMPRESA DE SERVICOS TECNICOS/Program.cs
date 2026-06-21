using ServicosTecnicos.Data;

namespace ServicosTecnicos;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var bancoDados = new BancoDados();
        bancoDados.CriarBancoETabelas();

        Application.Run(new Form1());
    }
}
