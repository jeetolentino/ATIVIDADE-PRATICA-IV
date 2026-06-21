using Microsoft.Data.SqlClient;

namespace ServicosTecnicos.Data;

public class BancoDados
{
    private readonly Conexao conexao = new();

    public void CriarBancoETabelas()
    {
        CriarBanco();
        CriarTabelas();
    }

    private void CriarBanco()
    {
        const string sql = @"
IF DB_ID('ServicosTecnicosDb') IS NULL
BEGIN
    CREATE DATABASE ServicosTecnicosDb;
END";

        using SqlConnection conn = conexao.ObterConexaoMaster();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.ExecuteNonQuery();
    }

    private void CriarTabelas()
    {
        const string sql = @"
IF OBJECT_ID('Clientes', 'U') IS NULL
BEGIN
    CREATE TABLE Clientes
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nome VARCHAR(100) NOT NULL,
        Telefone VARCHAR(30) NOT NULL,
        Endereco VARCHAR(200) NOT NULL
    );
END;

IF OBJECT_ID('Tecnicos', 'U') IS NULL
BEGIN
    CREATE TABLE Tecnicos
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nome VARCHAR(100) NOT NULL,
        Especialidade VARCHAR(100) NOT NULL
    );
END;

IF OBJECT_ID('OrdensServico', 'U') IS NULL
BEGIN
    CREATE TABLE OrdensServico
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ClienteId INT NOT NULL,
        TecnicoId INT NULL,
        TipoServico VARCHAR(30) NOT NULL,
        Descricao VARCHAR(300) NOT NULL,
        FormaExecucao VARCHAR(400) NULL,
        DataAbertura DATETIME2 NOT NULL,
        DataFinalizacao DATETIME2 NULL,
        Status VARCHAR(30) NOT NULL,
        ValorFinal DECIMAL(10,2) NULL,
        FOREIGN KEY (ClienteId) REFERENCES Clientes(Id),
        FOREIGN KEY (TecnicoId) REFERENCES Tecnicos(Id)
    );
END;";

        using SqlConnection conn = conexao.ObterConexao();
        conn.Open();

        using SqlCommand cmd = new(sql, conn);
        cmd.ExecuteNonQuery();
    }
}
