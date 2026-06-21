using Microsoft.Data.SqlClient;
using ServicosTecnicos.Data;
using ServicosTecnicos.Models;
using ServicosTecnicos.Services;
using System.Data;

namespace ServicosTecnicos.Repositories;

public class ServicosTecnicosRepository
{
    private readonly Conexao conexao = new();

    public int SalvarCliente(Cliente cliente)
    {
        const string sql = @"
INSERT INTO Clientes (Nome, Telefone, Endereco)
OUTPUT INSERTED.Id
VALUES (@Nome, @Telefone, @Endereco);";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
        cmd.Parameters.AddWithValue("@Telefone", cliente.Telefone);
        cmd.Parameters.AddWithValue("@Endereco", cliente.Endereco);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int SalvarTecnico(Tecnico tecnico)
    {
        const string sql = @"
INSERT INTO Tecnicos (Nome, Especialidade)
OUTPUT INSERTED.Id
VALUES (@Nome, @Especialidade);";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@Nome", tecnico.Nome);
        cmd.Parameters.AddWithValue("@Especialidade", tecnico.Especialidade);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int AbrirOrdem(int clienteId, string tipoServico, string descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ArgumentException("Informe a descricao da ordem de servico.");
        }

        TipoServico tipo = TipoServicoFactory.Criar(tipoServico);

        const string sql = @"
INSERT INTO OrdensServico
    (ClienteId, TipoServico, Descricao, FormaExecucao, DataAbertura, Status, ValorFinal)
OUTPUT INSERTED.Id
VALUES
    (@ClienteId, @TipoServico, @Descricao, @FormaExecucao, @DataAbertura, @Status, @ValorFinal);";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@ClienteId", clienteId);
        cmd.Parameters.AddWithValue("@TipoServico", tipo.Nome);
        cmd.Parameters.AddWithValue("@Descricao", descricao.Trim());
        cmd.Parameters.AddWithValue("@FormaExecucao", tipo.Executar());
        cmd.Parameters.AddWithValue("@DataAbertura", DateTime.Now);
        cmd.Parameters.AddWithValue("@Status", StatusOrdemServico.Aberta.ToString());
        cmd.Parameters.AddWithValue("@ValorFinal", tipo.CalcularValorFinal());
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void ExecutarOrdem(int ordemId, int tecnicoId)
    {
        const string sql = @"
UPDATE OrdensServico
SET TecnicoId = @TecnicoId,
    Status = @Status
WHERE Id = @Id;";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@Id", ordemId);
        cmd.Parameters.AddWithValue("@TecnicoId", tecnicoId);
        cmd.Parameters.AddWithValue("@Status", StatusOrdemServico.EmExecucao.ToString());
        cmd.ExecuteNonQuery();
    }

    public void FinalizarOrdem(int ordemId)
    {
        const string sql = @"
UPDATE OrdensServico
SET Status = @Status,
    DataFinalizacao = @DataFinalizacao
WHERE Id = @Id;";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@Id", ordemId);
        cmd.Parameters.AddWithValue("@Status", StatusOrdemServico.Finalizada.ToString());
        cmd.Parameters.AddWithValue("@DataFinalizacao", DateTime.Now);
        cmd.ExecuteNonQuery();
    }

    public DataTable ObterClientesTabela()
    {
        return ConsultarTabela("SELECT Id, Nome, Telefone, Endereco FROM Clientes ORDER BY Id;");
    }

    public DataTable ObterTecnicosTabela()
    {
        return ConsultarTabela("SELECT Id, Nome, Especialidade FROM Tecnicos ORDER BY Id;");
    }

    public DataTable ObterOrdensTabela()
    {
        return ConsultarTabela(@"
SELECT
    os.Id,
    c.Nome AS Cliente,
    t.Nome AS Tecnico,
    os.TipoServico,
    os.Descricao,
    os.FormaExecucao,
    os.Status,
    os.ValorFinal,
    os.DataAbertura,
    os.DataFinalizacao
FROM OrdensServico os
INNER JOIN Clientes c ON c.Id = os.ClienteId
LEFT JOIN Tecnicos t ON t.Id = os.TecnicoId
ORDER BY os.Id;");
    }

    public List<ComboItem> ObterClientesCombo()
    {
        return ObterCombo("SELECT Id, Nome FROM Clientes ORDER BY Nome;");
    }

    public List<ComboItem> ObterTecnicosCombo()
    {
        return ObterCombo("SELECT Id, Nome FROM Tecnicos ORDER BY Nome;");
    }

    public List<ComboItem> ObterOrdensCombo()
    {
        return ObterCombo(@"
SELECT os.Id, CAST(os.Id AS VARCHAR(10)) + ' - ' + c.Nome + ' - ' + os.TipoServico
FROM OrdensServico os
INNER JOIN Clientes c ON c.Id = os.ClienteId
ORDER BY os.Id;");
    }

    private DataTable ConsultarTabela(string sql)
    {
        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        using SqlDataAdapter adapter = new(cmd);

        DataTable tabela = new();
        adapter.Fill(tabela);
        return tabela;
    }

    private List<ComboItem> ObterCombo(string sql)
    {
        List<ComboItem> itens = new();

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            itens.Add(new ComboItem(reader.GetInt32(0), reader.GetString(1)));
        }

        return itens;
    }
}
