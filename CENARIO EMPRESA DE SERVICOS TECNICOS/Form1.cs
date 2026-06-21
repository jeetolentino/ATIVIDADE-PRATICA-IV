using ServicosTecnicos.Models;
using ServicosTecnicos.Repositories;

namespace ServicosTecnicos;

public class Form1 : Form
{
    private readonly ServicosTecnicosRepository repository = new();
    private readonly TabControl tabs = new();
    private readonly DataGridView grid = new();

    private TextBox txtClienteNome = null!;
    private TextBox txtClienteTelefone = null!;
    private TextBox txtClienteEndereco = null!;

    private TextBox txtTecnicoNome = null!;
    private TextBox txtTecnicoEspecialidade = null!;

    private ComboBox cboOrdemCliente = null!;
    private ComboBox cboOrdemTipo = null!;
    private TextBox txtOrdemDescricao = null!;

    private ComboBox cboExecucaoOrdem = null!;
    private ComboBox cboExecucaoTecnico = null!;
    private ComboBox cboFinalizarOrdem = null!;

    public Form1()
    {
        Text = "Empresa de Servicos Tecnicos";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1180, 740);
        Size = new Size(1180, 740);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(245, 247, 250);

        MontarTela();
        AtualizarTudo();
    }

    private void MontarTela()
    {
        Label titulo = new()
        {
            Text = "Cenario 03 - Empresa de Servicos Tecnicos",
            Dock = DockStyle.Top,
            Height = 58,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(15, 76, 92),
            ForeColor = Color.White
        };

        tabs.Dock = DockStyle.Top;
        tabs.Height = 305;
        tabs.TabPages.Add(CriarAbaClientes());
        tabs.TabPages.Add(CriarAbaTecnicos());
        tabs.TabPages.Add(CriarAbaOrdens());
        tabs.TabPages.Add(CriarAbaExecucao());
        tabs.TabPages.Add(CriarAbaConsultas());

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.RowHeadersVisible = false;

        Controls.Add(grid);
        Controls.Add(tabs);
        Controls.Add(titulo);
    }

    private TabPage CriarAbaClientes()
    {
        TabPage page = NovaAba("Clientes");
        txtClienteNome = AdicionarTextBox(page, "Nome", 35, 35, 360);
        txtClienteTelefone = AdicionarTextBox(page, "Telefone", 35, 105, 220);
        txtClienteEndereco = AdicionarTextBox(page, "Endereco", 290, 105, 430);
        AdicionarBotao(page, "Salvar cliente", 760, 105, CadastrarCliente);
        return page;
    }

    private TabPage CriarAbaTecnicos()
    {
        TabPage page = NovaAba("Tecnicos");
        txtTecnicoNome = AdicionarTextBox(page, "Nome", 35, 45, 360);
        txtTecnicoEspecialidade = AdicionarTextBox(page, "Especialidade", 430, 45, 360);
        AdicionarBotao(page, "Salvar tecnico", 830, 70, CadastrarTecnico);
        return page;
    }

    private TabPage CriarAbaOrdens()
    {
        TabPage page = NovaAba("Ordens");
        cboOrdemCliente = AdicionarCombo(page, "Cliente", 35, 35, 360);
        cboOrdemTipo = AdicionarCombo(page, "Tipo de servico", 430, 35, 220);
        cboOrdemTipo.Items.AddRange(new object[] { "Manutencao", "Instalacao", "Suporte" });
        cboOrdemTipo.SelectedIndex = 0;
        txtOrdemDescricao = AdicionarTextBox(page, "Descricao do problema/servico", 35, 110, 615);
        AdicionarBotao(page, "Abrir ordem", 700, 110, AbrirOrdem);
        return page;
    }

    private TabPage CriarAbaExecucao()
    {
        TabPage page = NovaAba("Execucao");
        cboExecucaoOrdem = AdicionarCombo(page, "Ordem de servico", 35, 35, 430);
        cboExecucaoTecnico = AdicionarCombo(page, "Tecnico", 500, 35, 300);
        AdicionarBotao(page, "Executar", 835, 60, ExecutarOrdem);
        cboFinalizarOrdem = AdicionarCombo(page, "Finalizar ordem", 35, 135, 430);
        AdicionarBotao(page, "Finalizar", 500, 160, FinalizarOrdem);
        return page;
    }

    private TabPage CriarAbaConsultas()
    {
        TabPage page = NovaAba("Consultas");
        AdicionarBotao(page, "Clientes", 35, 70, () => grid.DataSource = repository.ObterClientesTabela());
        AdicionarBotao(page, "Tecnicos", 190, 70, () => grid.DataSource = repository.ObterTecnicosTabela());
        AdicionarBotao(page, "Ordens", 345, 70, () => grid.DataSource = repository.ObterOrdensTabela());
        return page;
    }

    private void CadastrarCliente()
    {
        try
        {
            var cliente = new Cliente(txtClienteNome.Text, txtClienteTelefone.Text, txtClienteEndereco.Text);
            int id = repository.SalvarCliente(cliente);
            Mensagem($"Cliente cadastrado com ID {id}.");
            LimparTextos(txtClienteNome, txtClienteTelefone, txtClienteEndereco);
            AtualizarTudo();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void CadastrarTecnico()
    {
        try
        {
            var tecnico = new Tecnico(txtTecnicoNome.Text, txtTecnicoEspecialidade.Text);
            int id = repository.SalvarTecnico(tecnico);
            Mensagem($"Tecnico cadastrado com ID {id}.");
            LimparTextos(txtTecnicoNome, txtTecnicoEspecialidade);
            AtualizarTudo();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void AbrirOrdem()
    {
        try
        {
            int clienteId = IdSelecionado(cboOrdemCliente);
            int id = repository.AbrirOrdem(clienteId, cboOrdemTipo.Text, txtOrdemDescricao.Text);
            Mensagem($"Ordem aberta com ID {id}.");
            txtOrdemDescricao.Clear();
            AtualizarTudo();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void ExecutarOrdem()
    {
        try
        {
            repository.ExecutarOrdem(IdSelecionado(cboExecucaoOrdem), IdSelecionado(cboExecucaoTecnico));
            Mensagem("Ordem enviada para execucao.");
            AtualizarTudo();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void FinalizarOrdem()
    {
        try
        {
            repository.FinalizarOrdem(IdSelecionado(cboFinalizarOrdem));
            Mensagem("Ordem finalizada com valor a pagar.");
            AtualizarTudo();
        }
        catch (Exception ex)
        {
            Erro(ex);
        }
    }

    private void AtualizarTudo()
    {
        CarregarCombo(cboOrdemCliente, repository.ObterClientesCombo());
        CarregarCombo(cboExecucaoTecnico, repository.ObterTecnicosCombo());
        CarregarCombo(cboExecucaoOrdem, repository.ObterOrdensCombo());
        CarregarCombo(cboFinalizarOrdem, repository.ObterOrdensCombo());
        grid.DataSource = repository.ObterOrdensTabela();
    }

    private static TabPage NovaAba(string titulo)
    {
        return new TabPage(titulo) { BackColor = Color.White };
    }

    private static TextBox AdicionarTextBox(Control parent, string label, int x, int y, int width)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(x, y), AutoSize = true });
        TextBox textBox = new() { Location = new Point(x, y + 25), Width = width, Height = 30 };
        parent.Controls.Add(textBox);
        return textBox;
    }

    private static ComboBox AdicionarCombo(Control parent, string label, int x, int y, int width)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(x, y), AutoSize = true });
        ComboBox combo = new() { Location = new Point(x, y + 25), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
        parent.Controls.Add(combo);
        return combo;
    }

    private static void AdicionarBotao(Control parent, string text, int x, int y, Action action)
    {
        Button button = new()
        {
            Text = text,
            Location = new Point(x, y),
            Width = 135,
            Height = 42,
            BackColor = Color.FromArgb(15, 118, 110),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        parent.Controls.Add(button);
    }

    private static void CarregarCombo(ComboBox combo, List<ComboItem> itens)
    {
        combo.DataSource = null;
        combo.DataSource = itens;
        combo.DisplayMember = nameof(ComboItem.Texto);
        combo.ValueMember = nameof(ComboItem.Id);
    }

    private static int IdSelecionado(ComboBox combo)
    {
        if (combo.SelectedItem is not ComboItem item)
        {
            throw new InvalidOperationException("Selecione um item valido.");
        }

        return item.Id;
    }

    private static void LimparTextos(params TextBox[] textBoxes)
    {
        foreach (TextBox textBox in textBoxes)
        {
            textBox.Clear();
        }
    }

    private static void Mensagem(string message)
    {
        MessageBox.Show(message, "Servicos Tecnicos", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void Erro(Exception ex)
    {
        MessageBox.Show(ex.Message, "Atencao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
