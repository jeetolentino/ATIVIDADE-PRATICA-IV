# Cenario 03 - Empresa de Servicos Tecnicos

Sistema desktop desenvolvido em C# com Windows Forms para controle de clientes, tecnicos e ordens de servico de uma empresa de servicos tecnicos.

O projeto utiliza SQL Server LocalDB e cria automaticamente o banco de dados necessario na primeira execucao.

## Objetivo do trabalho

O objetivo e representar um sistema simples de atendimento tecnico, aplicando conceitos de:

- Programacao orientada a objetos;
- Separacao de responsabilidades em camadas;
- Cadastro e consulta de dados;
- Uso de banco de dados relacional;
- Heranca e polimorfismo para os tipos de servico.

## Funcionalidades

- Cadastro de clientes com nome, telefone e endereco;
- Cadastro de tecnicos com nome e especialidade;
- Abertura de ordens de servico vinculadas a um cliente;
- Escolha do tipo de servico: Manutencao, Instalacao ou Suporte;
- Definicao automatica da forma de execucao de acordo com o tipo de servico;
- Calculo automatico do valor final de acordo com o servico escolhido;
- Atribuicao de tecnico para execucao da ordem;
- Finalizacao da ordem de servico;
- Consulta de clientes, tecnicos e ordens em uma grade;
- Validacao basica para evitar cadastro com campos obrigatorios em branco.

## Requisitos

Para executar o projeto, e necessario ter instalado:

- Windows;
- Visual Studio 2022 ou superior;
- .NET 10 SDK;
- SQL Server LocalDB.

O LocalDB normalmente e instalado junto com o Visual Studio quando a carga de trabalho de desenvolvimento .NET para desktop e banco de dados esta habilitada.

## Como executar

1. Abra a pasta do projeto.
2. Abra o arquivo da solucao:

```text
ServicosTecnicos.sln
```

3. No Visual Studio, defina o projeto `ServicosTecnicos` como projeto de inicializacao.
4. Execute usando `F5` ou o botao de iniciar.

Tambem e possivel compilar pelo terminal:

```text
dotnet build ServicosTecnicos.sln
```

## Banco de dados

O sistema cria automaticamente o banco:

```text
ServicosTecnicosDb
```

Servidor utilizado:

```text
(localdb)\MSSQLLocalDB
```

Tabelas criadas:

- `Clientes`;
- `Tecnicos`;
- `OrdensServico`.

### Tabela Clientes

Armazena os dados basicos dos clientes atendidos pela empresa.

Campos principais:

- `Id`;
- `Nome`;
- `Telefone`;
- `Endereco`.

### Tabela Tecnicos

Armazena os profissionais responsaveis pelos atendimentos.

Campos principais:

- `Id`;
- `Nome`;
- `Especialidade`.

### Tabela OrdensServico

Armazena as ordens abertas para os clientes.

Campos principais:

- `Id`;
- `ClienteId`;
- `TecnicoId`;
- `TipoServico`;
- `Descricao`;
- `FormaExecucao`;
- `DataAbertura`;
- `DataFinalizacao`;
- `Status`;
- `ValorFinal`.

## Tipos de servico

O sistema possui tres tipos de servico, implementados por classes especificas:

| Tipo | Valor base | Forma de execucao |
| --- | ---: | --- |
| Manutencao | R$ 180,00 | Diagnosticar problema, reparar componentes e testar funcionamento |
| Instalacao | R$ 250,00 | Preparar local, instalar equipamento, configurar e orientar o cliente |
| Suporte | R$ 120,00 | Atender solicitacao, orientar usuario e validar resolucao |

Esses tipos usam a classe base `TipoServico`, permitindo aplicar heranca e polimorfismo.

## Estrutura do projeto

```text
ServicosTecnicos/
|-- Data/
|   |-- BancoDados.cs
|   `-- Conexao.cs
|-- Models/
|   |-- Cliente.cs
|   |-- ComboItem.cs
|   |-- OrdemServico.cs
|   |-- StatusOrdemServico.cs
|   `-- Tecnico.cs
|-- Repositories/
|   `-- ServicosTecnicosRepository.cs
|-- Services/
|   |-- InstalacaoServico.cs
|   |-- ManutencaoServico.cs
|   |-- SuporteServico.cs
|   |-- TipoServico.cs
|   `-- TipoServicoFactory.cs
|-- Form1.cs
|-- Program.cs
|-- ServicosTecnicos.csproj
`-- ServicosTecnicos.sln
```

## Organizacao das classes

- `Program.cs`: inicializa a aplicacao, cria o banco/tabelas e abre a tela principal.
- `Form1.cs`: contem a interface grafica e os eventos dos botoes.
- `BancoDados.cs`: cria o banco de dados e as tabelas caso ainda nao existam.
- `Conexao.cs`: centraliza a string de conexao com o SQL Server LocalDB.
- `ServicosTecnicosRepository.cs`: executa as operacoes de cadastro, atualizacao e consulta no banco.
- `Cliente.cs` e `Tecnico.cs`: representam as entidades principais do sistema.
- `TipoServico.cs`: classe base para os tipos de servico.
- `TipoServicoFactory.cs`: cria o tipo de servico correto de acordo com a escolha do usuario.

## Fluxo de uso

1. Cadastre um cliente.
2. Cadastre um tecnico.
3. Abra uma ordem de servico escolhendo cliente, tipo e descricao.
4. Na aba de execucao, selecione a ordem e o tecnico responsavel.
5. Finalize a ordem.
6. Consulte os registros pela aba de consultas.

## Melhorias implementadas

Alem das funcionalidades principais, o sistema possui uma melhoria simples de validacao:

- Campos obrigatorios de cliente, tecnico e descricao da ordem nao podem ser salvos em branco;
- Os textos digitados sao tratados com `Trim()`, removendo espacos no inicio e no fim;
- Quando algum dado obrigatorio nao e informado, o sistema exibe uma mensagem amigavel ao usuario.

## Tecnologias utilizadas

- C#;
- .NET 10;
- Windows Forms;
- SQL Server LocalDB;
- Microsoft.Data.SqlClient.

## Observacoes

- O banco e criado automaticamente na primeira execucao.
- Caso o LocalDB nao esteja instalado, o sistema pode exibir erro de conexao ao iniciar.
- O projeto foi pensado para fins academicos, com foco em clareza da estrutura e demonstracao dos conceitos solicitados.
