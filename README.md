# Cenario 02 - Empresa de Servicos Tecnicos

Sistema em C# com Windows Forms e SQL Server LocalDB para controle de servicos tecnicos.

## Funcionalidades

- Cadastro de clientes;
- Cadastro de tecnicos;
- Abertura de ordens de servico;
- Tipos de servico: Manutencao, Instalacao e Suporte;
- Cada tipo possui preco e forma de execucao diferentes;
- Tecnico executa a ordem;
- Ordem e finalizada com valor a pagar;
- Consultas em grade.

## Banco de dados

O sistema cria automaticamente o banco:

```text
ServicosTecnicosDb
```

Tabelas:

- `Clientes`
- `Tecnicos`
- `OrdensServico`

## Como abrir

Abra no Visual Studio:

```text
ServicosTecnicos.sln
```

Depois execute o projeto `ServicosTecnicos`.

## Tecnologias

- C#
- .NET 10
- Windows Forms
- SQL Server LocalDB
