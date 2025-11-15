using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static NewBytin.TelaChat;
using static NewBytin.TelaDeChamados;
using static NewBytin.TelaDeLogin;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace NewBytin
{
    public partial class TelaDeChamados : Form
    {
        private string emailUsuarioAtual;

        public TelaDeChamados()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            panel1.Dock = DockStyle.Fill;

            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.SqlLogado(dados.email, dados.senha);
            flpChat.AutoScrollPosition = new Point(0, 0);
            label1.Text = Busca.nomeRetornado;
            label2.Text = Busca.emailRetornado;
            emailUsuarioAtual = Busca.emailRetornado;
            if (Busca.FotoPerfil == null) { } else { panel5.BackgroundImage = Image.FromFile(Busca.FotoPerfil); }
                
            ChatBotTI chatBotTI = new ChatBotTI();

            //Conta Novoretorno = new Conta(ContarChamados());
            //Novoretorno.RetornoChamados();
            RetornoChamados(Busca.emailRetornado);
            flpChat.AutoScrollPosition = new Point(0, 0);
            flpChat.Width = PnChat.Width;
            flpChat.AutoScrollPosition = new Point(0, 0);
            label3.Text = (String)ContarNovosChamados().ToString();

            if (ContarNovosChamados() > 0)
            {
                label3.Text = ContarNovosChamados().ToString();
            }
            else { label3.Visible = false; }



            int indiceProcurado = 1;



            // Corrige caso o usuário digite 1, mas o índice comece em 0
            indiceProcurado -= 1;

            // Verifica se o índice é válido
            if (indiceProcurado < 0 || indiceProcurado >= flpChat.Controls.Count)
            {
                MessageBox.Show("Posição fora do intervalo.");
                return;
            }

            // Percorre todos os painéis e altera cor
            for (int i = 0; i < flpChat.Controls.Count; i++)
            {
                if (flpChat.Controls[i] is Panel painel)
                {
                    if (i == indiceProcurado)
                    {
                        painel.BackColor = Color.Gray; // painel selecionado
                        flpChat.ScrollControlIntoView(painel); // rola até ele
                    }
                    else
                    {
                        painel.BackColor = Color.FromArgb(30, 30, 30); // outros
                    }
                }
            }
        }
            

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BtMensagensOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.White;
            BtChamadasOpções.ForeColor = Color.DimGray;
            BtNotificaçõesOpções.ForeColor = Color.DimGray;
            BtPerfilOpções.ForeColor = Color.DimGray;
            panel3.Location = new Point(panel3.Location.X, 82);
        }

        private void BtChamadasOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtChamadasOpções.ForeColor = Color.White;
            BtNotificaçõesOpções.ForeColor = Color.DimGray;
            BtPerfilOpções.ForeColor = Color.DimGray;
            panel3.Location = new Point(panel3.Location.X, 124);

        }

        private void BtNotificaçõesOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtChamadasOpções.ForeColor = Color.DimGray;
            BtNotificaçõesOpções.ForeColor = Color.White;
            BtPerfilOpções.ForeColor = Color.DimGray;
            panel3.Location = new Point(panel3.Location.X, 168);
        }

        private void BtPerfilOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtChamadasOpções.ForeColor = Color.DimGray;
            BtNotificaçõesOpções.ForeColor = Color.DimGray;
            BtPerfilOpções.ForeColor = Color.White;
            panel3.Location = new Point(panel3.Location.X, 209);
        }

        private void BtMensagensOpções_Click(object sender, EventArgs e)
        {
            
            TelaChat NovatelaChamados = Application.OpenForms["TelaChat"] as TelaChat;
            NovatelaChamados.Show();
            this.Close();


        }

        private void BtOpçõesSair_Click(object sender, EventArgs e)
        {
            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.SqlLogado(dados.email, dados.senha);

            Busca.AtualizarLogado(0);

            TelaDeLogin NovatelaLogin = Application.OpenForms["TelaDeLogin"] as TelaDeLogin;
            NovatelaLogin.Show();
            this.Close();
        }

        private void BtOpçõesChat_Click(object sender, EventArgs e)
        {
            if (PnOpçõesChat.Width == 0)


            {
                BtOpçõesChat.Location = new Point(280, BtOpçõesChat.Location.Y);

                flpChat.AutoScroll = true;
                PnOpçõesChat.Width = 230;


                PnChat.Width = this.ClientSize.Width - (PnOpçõesChat.Width + 20);
                panel6.Width = PnChat.Width + 50;
                PnChat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;



                panel6.Location = new Point(PnOpçõesChat.Width - 340, panel6.Location.Y);
                PnChat.Location = new Point(PnOpçõesChat.Width + BtOpçõesChat.Width, PnChat.Location.Y);
                PnChat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

                BtOpçõesChat.Location = new Point(PnOpçõesChat.Width, BtOpçõesChat.Location.Y);
                pictureBox1.Location = new Point(PnChat.Location.X + 10, pictureBox1.Location.Y);
                label4.Location = new Point(PnChat.Location.X + pictureBox1.Width, pictureBox1.Location.Y);
                //PnChat.Width = 1475;

                Sql Busca = new Sql(dados.email, dados.senha);
                Busca.SqlLogado(dados.email, dados.senha);

                label1.Text = Busca.nomeRetornado;
                label2.Text = Busca.emailRetornado;
                flpChat.Width = PnChat.Width;

                flpChat.Location = new Point(3, flpChat.Location.Y);

            }

            else
            {
                BtOpçõesChat.Location = new Point(0, BtOpçõesChat.Location.Y);
                //PnChat.Width = 1725;//1173
                flpChat.AutoScroll = true;
                PnChat.Width = this.ClientSize.Width - 200;
                PnChat.Location = new Point((this.ClientSize.Width - PnChat.Width) / 2, PnChat.Location.Y);
                PnChat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                panel6.Location = new Point(PnChat.Location.X, panel6.Location.Y);
                PnOpçõesChat.Width = 0;
                panel6.Width = PnChat.Width;
                pictureBox1.Location = new Point(PnChat.Location.X + 10, pictureBox1.Location.Y);

                BtOpçõesChat.Location = new Point(0, BtOpçõesChat.Location.Y);
                //PnChat.Width = 1725;//1173
                label4.Location = new Point(PnChat.Location.X + pictureBox1.Width, pictureBox1.Location.Y);

                //button1.Location = new Point(1680, button1.Location.Y);

                flpChat.Width = PnChat.Width;
                flpChat.Location = new Point((this.ClientSize.Width - flpChat.Width) / 2, flpChat.Location.Y);

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {


            //Conta Novoretorno = new Conta(ContarChamados());
            //Novoretorno.RetornoChamados();
            RetornoChamados(label2.Text);
            flpChat.AutoScrollPosition = new Point(0, 0);



           

        }
        public class Chamado
        {
            public int IdChamado { get; set; }
            public string NumeroChamado { get; set; }
            public DateTime DataAbertura { get; set; }
            public string Status { get; set; }
            public string Prioridade { get; set; }
            public string TipoProblema { get; set; }
            public string Descricao { get; set; }
            public string Anexo { get; set; }
            public string SetorSolicitante { get; set; }
            public string NomeSolicitante { get; set; }
            public string EmailSolicitante { get; set; }
            public string TelefoneSolicitante { get; set; }
            public string TecnicoResponsavel { get; set; }
            public DateTime? DataAtendimento { get; set; }
            public string SolucaoAplicada { get; set; }
            public string TempoResolucao { get; set; }
            public DateTime? DataFechamento { get; set; }
            public string Observacoes { get; set; }
            public string Cancelamento { get; set; }

            public int Ordem { get; set; }

            public int ImagemUsuário { get; set; }


        }
        private void AddMessage(int conta, bool isUser)
        {
        }
        public void AtualizarChamados(string emailUsuario)
        {
            flpChat.Controls.Clear();  // limpa os painéis existentes
            RetornoChamados(emailUsuario); // recria os painéis do usuário específico
        }


        public void RetornoChamados(string emailUsuario)
        {
            this.emailUsuarioAtual = emailUsuario;

            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";

            using (SqlConnection conexao = new SqlConnection(connectionString))
            {
                conexao.Open();

                string query = @"
            SELECT 
                ROW_NUMBER() OVER (ORDER BY DataAbertura DESC) AS NumeroOrdem, * 
            FROM Chamados 
            WHERE EmailSolicitante = @Email";

                SqlCommand cmd = new SqlCommand(query, conexao);
                cmd.Parameters.AddWithValue("@Email", emailUsuario);
                SqlDataReader leitor = cmd.ExecuteReader();

                // Limpa o painel de chamados
                flpChat.Controls.Clear();

                // ⚠️ Verifica se o leitor retornou algum registro
                if (!leitor.HasRows)
                {
                    // Nenhum chamado encontrado
                    Label lblVazio = new Label();
                    lblVazio.Text = "Nenhum chamado aberto encontrado para este usuário.";
                    lblVazio.ForeColor = Color.LightGray;
                    lblVazio.Font = new Font("Segoe UI", 12, FontStyle.Italic);
                    lblVazio.AutoSize = true;
                    lblVazio.Padding = new Padding(20);
                    flpChat.Controls.Add(lblVazio);
                    return; // sai do método sem tentar ler
                }

                // Se houver registros, percorre normalmente
                while (leitor.Read())
                {
                    Chamado chamado = new Chamado()
                    {
                        Ordem = Convert.ToInt32(leitor["NumeroOrdem"]),
                        IdChamado = (int)leitor["IdChamado"],
                        NumeroChamado = leitor["NumeroChamado"].ToString(),
                        DataAbertura = (DateTime)leitor["DataAbertura"],
                        Status = leitor["Status"].ToString(),
                        Prioridade = leitor["Prioridade"].ToString(),
                        TipoProblema = leitor["TipoProblema"].ToString(),
                        Descricao = leitor["Descricao"].ToString(),
                    
                        
                        NomeSolicitante = leitor["NomeSolicitante"].ToString(),
                        EmailSolicitante = leitor["EmailSolicitante"].ToString(),
                        TelefoneSolicitante = leitor["TelefoneSolicitante"] as string,
                        TecnicoResponsavel = leitor["TecnicoResponsavel"] as string,
                        DataAtendimento = leitor["DataAtendimento"] == DBNull.Value ? null : (DateTime?)leitor["DataAtendimento"],
                        SolucaoAplicada = leitor["SolucaoAplicada"] as string,
                        TempoResolucao = leitor["TempoResolucao"] as string,
                        DataFechamento = leitor["DataFechamento"] == DBNull.Value ? null : (DateTime?)leitor["DataFechamento"],
                        Observacoes = leitor["Observacoes"] as string,
                        Cancelamento = leitor["Cancelamento"] as string
                    };

                    //for (int i = 1; i <= conta; i++) {



                    // Cria o Label da mensagem
                    Label lblMessage = new Label();
                    Label lblMessageid = new Label();
                    Label lblMessageDataAbertura = new Label();
                    Label lblMessagStatus = new Label();
                    Label lblMessagePrioridade = new Label();
                    Label lblMessageTipoProblema = new Label();
                    Label lblMessageDescrição = new Label();
                    Label lblMessageSetorSolicitante = new Label();
                    Label lblMessageNomeSolicitante = new Label();
                    Label lblMessageEmailSolicitante = new Label();
                    Label lblMessageNomeTelefoneSolicitante = new Label();
                    Label lblMessageNomeDataAtendimento = new Label();
                    Label lblMessageNomeSolucaoAplicada = new Label();
                    Label lblMessageNomeTempoResolucao = new Label();
                    Label lblMessageNomeDataFechamento = new Label();
                    Label lblMessageNomeObservacoes = new Label();
                    Label lblMessageNomeTecnico = new Label();
                    Label lblMessageTextStatus = new Label();

                    //Mensagem
                    lblMessage.Text = "";
                    lblMessage.Size = new Size(800, 100);
                    lblMessage.Visible = true;
                    lblMessage.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessage.Padding = new Padding(10);
                    lblMessage.BackColor = Color.Transparent;
                    lblMessage.ForeColor = Color.White;
                    lblMessage.Font = new Font("Segoe UI", 8);
                    lblMessage.TextAlign = ContentAlignment.MiddleRight;
                    lblMessage.AutoSize = true;

                    //Id
                    lblMessageid.Text = "Chamado N: " + chamado.Ordem;
                    lblMessageid.Size = new Size(800, 100);
                    lblMessageid.Visible = true;
                    lblMessageid.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageid.Padding = new Padding(10);
                    lblMessageid.BackColor = Color.Transparent;
                    lblMessageid.ForeColor = Color.White;
                    lblMessageid.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    lblMessageid.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageid.AutoSize = true;

                    //DataAbertura
                    lblMessageDataAbertura.Text = "Data Abertura: " + chamado.DataAbertura;
                    lblMessageDataAbertura.Size = new Size(800, 100);
                    lblMessageDataAbertura.Visible = true;
                    lblMessageDataAbertura.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageDataAbertura.Padding = new Padding(10);
                    lblMessageDataAbertura.BackColor = Color.Transparent;
                    lblMessageDataAbertura.ForeColor = Color.White;
                    lblMessageDataAbertura.Font = new Font("Segoe UI", 8);
                    lblMessageDataAbertura.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageDataAbertura.AutoSize = true;

                    //Status
                    lblMessagStatus.Text = chamado.Status;
                    lblMessagStatus.Size = new Size(800, 100);
                    lblMessagStatus.Visible = true;
                    lblMessagStatus.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessagStatus.Padding = new Padding(10);
                    lblMessagStatus.BackColor = Color.Transparent;

                    lblMessagStatus.Font = new Font("Segoe UI", 15);
                    lblMessagStatus.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessagStatus.AutoSize = true;

                    //TextProridade
                    lblMessageTextStatus.Text = "Prioridade: ";
                    lblMessageTextStatus.Size = new Size(800, 100);
                    lblMessageTextStatus.Visible = true;
                    lblMessageTextStatus.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageTextStatus.Padding = new Padding(10);
                    lblMessageTextStatus.BackColor = Color.Transparent;
                    lblMessageTextStatus.ForeColor = Color.White;
                    lblMessageTextStatus.Font = new Font("Segoe UI", 8);
                    lblMessageTextStatus.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageTextStatus.AutoSize = true;
                    //Prioridade
                    lblMessagePrioridade.Text = chamado.Prioridade;
                    lblMessagePrioridade.Size = new Size(800, 100);
                    lblMessagePrioridade.Visible = true;
                    lblMessagePrioridade.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessagePrioridade.Padding = new Padding(10);
                    lblMessagePrioridade.BackColor = Color.Transparent;

                    switch (lblMessagePrioridade.Text)
                    {
                        case "Alta":
                            lblMessagePrioridade.ForeColor = Color.Red;
                            break;

                        case "Média":
                            lblMessagePrioridade.ForeColor = Color.Yellow;
                            break;

                        case "Baixa":
                            lblMessagePrioridade.ForeColor = Color.Green;
                            break;

                        default:
                            lblMessagePrioridade.ForeColor = Color.Gray;
                            break;
                    }
                    lblMessagePrioridade.Font = new Font("Segoe UI", 8);
                    lblMessagePrioridade.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessagePrioridade.AutoSize = true;
                    //TipoProblema
                    lblMessageTipoProblema.Text = "Tipo de Problema: " + chamado.TipoProblema;
                    lblMessageTipoProblema.Size = new Size(800, 100);
                    lblMessageTipoProblema.Visible = true;
                    lblMessageTipoProblema.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageTipoProblema.Padding = new Padding(10);
                    lblMessageTipoProblema.BackColor = Color.Transparent;
                    lblMessageTipoProblema.ForeColor = Color.White;
                    lblMessageTipoProblema.Font = new Font("Segoe UI", 8);
                    lblMessageTipoProblema.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageTipoProblema.AutoSize = true;
                    //SetorSolicitante
                    lblMessageSetorSolicitante.Text = "Setor Solicitante: " + chamado.SetorSolicitante;
                    lblMessageSetorSolicitante.Size = new Size(800, 100);
                    lblMessageSetorSolicitante.Visible = true;
                    lblMessageSetorSolicitante.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageSetorSolicitante.Padding = new Padding(10);
                    lblMessageSetorSolicitante.BackColor = Color.Transparent;
                    lblMessageSetorSolicitante.ForeColor = Color.White;
                    lblMessageSetorSolicitante.Font = new Font("Segoe UI", 8);
                    lblMessageSetorSolicitante.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageSetorSolicitante.AutoSize = true;
                    //NomeSolicitante
                    lblMessageNomeSolicitante.Text = "Nome Solicitante: " + chamado.NomeSolicitante;
                    lblMessageNomeSolicitante.Size = new Size(800, 100);
                    lblMessageNomeSolicitante.Visible = true;
                    lblMessageNomeSolicitante.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageNomeSolicitante.Padding = new Padding(10);
                    lblMessageNomeSolicitante.BackColor = Color.Transparent;
                    lblMessageNomeSolicitante.ForeColor = Color.White;
                    lblMessageNomeSolicitante.Font = new Font("Segoe UI", 8);
                    lblMessageNomeSolicitante.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageNomeSolicitante.AutoSize = true;
                    //EmailSolicitante
                    lblMessageEmailSolicitante.Text = "E-mail Solicitante: " + chamado.EmailSolicitante;
                    lblMessageEmailSolicitante.Size = new Size(800, 100);
                    lblMessageEmailSolicitante.Visible = true;
                    lblMessageEmailSolicitante.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageEmailSolicitante.Padding = new Padding(10);
                    lblMessageEmailSolicitante.BackColor = Color.Transparent;
                    lblMessageEmailSolicitante.ForeColor = Color.White;
                    lblMessageEmailSolicitante.Font = new Font("Segoe UI", 8);
                    lblMessageEmailSolicitante.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageEmailSolicitante.AutoSize = true;
                    //TelefoneSolicitante
                    lblMessageNomeTelefoneSolicitante.Text = "Telefone: " + chamado.TelefoneSolicitante;
                    lblMessageNomeTelefoneSolicitante.Size = new Size(800, 100);
                    lblMessageNomeTelefoneSolicitante.Visible = true;
                    lblMessageNomeTelefoneSolicitante.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageNomeTelefoneSolicitante.Padding = new Padding(10);
                    lblMessageNomeTelefoneSolicitante.BackColor = Color.Transparent;
                    lblMessageNomeTelefoneSolicitante.ForeColor = Color.White;
                    lblMessageNomeTelefoneSolicitante.Font = new Font("Segoe UI", 8);
                    lblMessageNomeTelefoneSolicitante.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageNomeTelefoneSolicitante.AutoSize = true;
                    //TecnicoResponsavel
                    lblMessageNomeTecnico.Text = "Técnico: " + chamado.TecnicoResponsavel;
                    lblMessageNomeTecnico.Size = new Size(800, 100);
                    lblMessageNomeTecnico.Visible = true;
                    lblMessageNomeTecnico.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageNomeTecnico.Padding = new Padding(10);
                    lblMessageNomeTecnico.BackColor = Color.Transparent;
                    lblMessageNomeTecnico.ForeColor = Color.White;
                    lblMessageDataAbertura.Font = new Font("Segoe UI", 8);
                    lblMessageNomeTecnico.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageNomeTecnico.AutoSize = true;
                    // DataAtendimento
                    lblMessageNomeDataAtendimento.Text = "Data atendimento: " + chamado.DataAtendimento;
                    lblMessageNomeDataAtendimento.Size = new Size(800, 100);
                    lblMessageNomeDataAtendimento.Visible = true;
                    lblMessageNomeDataAtendimento.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageNomeDataAtendimento.Padding = new Padding(10);
                    lblMessageNomeDataAtendimento.BackColor = Color.Transparent;
                    lblMessageNomeDataAtendimento.ForeColor = Color.White;
                    lblMessageNomeDataAtendimento.Font = new Font("Segoe UI", 8);
                    lblMessageNomeDataAtendimento.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageNomeDataAtendimento.AutoSize = true;
                    //SolucaoAplicada
                    lblMessageNomeSolucaoAplicada.Text = "Solução: " + chamado.SolucaoAplicada;
                    lblMessageNomeSolucaoAplicada.Size = new Size(800, 100);
                    lblMessageNomeSolucaoAplicada.Visible = true;
                    lblMessageNomeSolucaoAplicada.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageNomeSolucaoAplicada.Padding = new Padding(10);
                    lblMessageNomeSolucaoAplicada.BackColor = Color.Transparent;
                    lblMessageNomeSolucaoAplicada.ForeColor = Color.White;
                    lblMessageNomeSolucaoAplicada.Font = new Font("Segoe UI", 8);
                    lblMessageNomeSolucaoAplicada.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageNomeSolucaoAplicada.AutoSize = true;
                    //TempoResolucao
                    lblMessageNomeTempoResolucao.Text = "Tempo Resolução: " + chamado.TempoResolucao;
                    lblMessageNomeTempoResolucao.Size = new Size(800, 100);
                    lblMessageNomeTempoResolucao.Visible = true;
                    lblMessageNomeTempoResolucao.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageNomeTempoResolucao.Padding = new Padding(10);
                    lblMessageNomeTempoResolucao.BackColor = Color.Transparent;
                    lblMessageNomeTempoResolucao.ForeColor = Color.White;
                    lblMessageNomeTempoResolucao.Font = new Font("Segoe UI", 8);
                    lblMessageNomeTempoResolucao.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageNomeTempoResolucao.AutoSize = true;
                    //DataFechamento
                    lblMessageNomeDataFechamento.Text = "Data Fechamento: " + chamado.DataFechamento;
                    lblMessageNomeDataFechamento.Size = new Size(800, 100);
                    lblMessageNomeDataFechamento.Visible = true;
                    lblMessageNomeDataFechamento.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageNomeDataFechamento.Padding = new Padding(10);
                    lblMessageNomeDataFechamento.BackColor = Color.Transparent;
                    lblMessageNomeDataFechamento.ForeColor = Color.White;
                    lblMessageNomeDataFechamento.Font = new Font("Segoe UI", 8);
                    lblMessageNomeDataFechamento.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageNomeDataFechamento.AutoSize = true;

                    //Descrição
                    lblMessageDescrição.Text = "Descrição: " + chamado.Descricao;
                    lblMessageDescrição.Size = new Size(800, 100);
                    lblMessageDescrição.Visible = true;
                    lblMessageDescrição.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageDescrição.Padding = new Padding(10);
                    lblMessageDescrição.BackColor = Color.Transparent;
                    lblMessageDescrição.ForeColor = Color.White;
                    lblMessageDescrição.Font = new Font("Segoe UI", 8);
                    lblMessageDescrição.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageDescrição.AutoSize = true;

                    //Observações
                    lblMessageNomeObservacoes.Text = "Observação: " + chamado.Observacoes;
                    lblMessageNomeObservacoes.Size = new Size(800, 100);
                    lblMessageNomeObservacoes.Visible = true;
                    lblMessageNomeObservacoes.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageNomeObservacoes.Padding = new Padding(10);
                    lblMessageNomeObservacoes.BackColor = Color.Transparent;
                    lblMessageNomeObservacoes.ForeColor = Color.White;
                    lblMessageNomeObservacoes.Font = new Font("Segoe UI", 8);
                    lblMessageNomeObservacoes.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageNomeObservacoes.AutoSize = true;
                    // Cria um painel para alinhar a mensagem
                    Panel pnlMessage = new Panel();
                    pnlMessage.Width = 1600; //flpChat.Width + PnOpçõesChat.Width;// + 420;  // espaço total disponível
                    pnlMessage.Padding = new Padding(5);
                    pnlMessage.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
                    pnlMessage.BackColor = Color.FromArgb(30, 30, 30);
                    pnlMessage.Height = 300;
                    pnlMessage.Tag = chamado.IdChamado;

                    Panel pnlMessageDados = new Panel();
                    pnlMessageDados.Width = pnlMessage.Width; // espaço total disponível
                    pnlMessageDados.Padding = new Padding(0);
                    pnlMessageDados.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
                    pnlMessageDados.BackColor = Color.Black;
                    pnlMessageDados.BorderStyle = BorderStyle.Fixed3D;
                    pnlMessageDados.Height = 100;
                    pnlMessageDados.Enabled = false;

                    // Panel pnlimageEd = new Panel();
                    // pnlimageEd.Padding = new Padding(5);
                    // pnlimageEd.MaximumSize = new Size(20, 20);
                    // pnlimage.BackgroundImage = isUser ? Image.FromFile("C:\\Users\\4886224\\Downloads\\user.png") : Image.FromFile("C:\\Users\\4886224\\Downloads\\robot-assistant.png");
                    //pnlimage.BackgroundImage = isUser ? Image.FromFile("C:\\Users\\igor2\\Downloads\\Picture1.png") : Image.FromFile("C:\\Users\\igor2\\Downloads\\Picture2.png");
                    //pnlimageEd.BackgroundImage = Image.FromFile("C:\\Users\\4886224\\Downloads\\edit.png");
                    //pnlimageEd.BackgroundImageLayout = ImageLayout.Stretch;


                    Panel pnlimageDeletar = new Panel();
                    pnlimageDeletar.Padding = new Padding(5);
                    pnlimageDeletar.MaximumSize = new Size(20, 20);
                    pnlimageDeletar.BackgroundImage = Image.FromFile("E:\\delete.png");
                    pnlimageDeletar.BackgroundImageLayout = ImageLayout.Stretch;
                    pnlimageDeletar.Tag = chamado.IdChamado;


                    // Alinha à esquerda ou à direita

                    lblMessage.Anchor = AnchorStyles.Top;
                    lblMessageid.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageDataAbertura.TextAlign = ContentAlignment.MiddleRight;
                    lblMessagStatus.TextAlign = ContentAlignment.MiddleRight;
                    lblMessagePrioridade.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageTipoProblema.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageDescrição.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageSetorSolicitante.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageNomeSolicitante.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageEmailSolicitante.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageNomeTelefoneSolicitante.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageNomeDataAtendimento.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageNomeSolucaoAplicada.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageNomeTempoResolucao.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageNomeDataFechamento.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageNomeObservacoes.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageNomeObservacoes.TextAlign = ContentAlignment.MiddleRight;


                    // Adiciona o Label ao painel
                    //pnlMessage.Controls.Add(pnlimage);
                    //pnlMessage.Controls.Add(lblMessage);
                    pnlMessage.Controls.Add(lblMessageid);
                    pnlMessageDados.Controls.Add(lblMessageDataAbertura);
                    pnlMessageDados.Controls.Add(lblMessagStatus);
                    pnlMessage.Controls.Add(lblMessagePrioridade);

                    pnlMessage.Controls.Add(lblMessageTipoProblema);
                    pnlMessage.Controls.Add(lblMessageDescrição);
                    //pnlMessage.Controls.Add(lblMessageSetorSolicitante);
                    //pnlMessage.Controls.Add(lblMessageNomeSolicitante);
                    //pnlMessage.Controls.Add(lblMessageEmailSolicitante);
                    //pnlMessage.Controls.Add(lblMessageNomeTelefoneSolicitante);
                    pnlMessageDados.Controls.Add(lblMessageNomeDataAtendimento);
                    pnlMessage.Controls.Add(lblMessageNomeSolucaoAplicada);
                    pnlMessage.Controls.Add(lblMessageNomeTempoResolucao);
                    pnlMessageDados.Controls.Add(lblMessageNomeDataFechamento);
                    pnlMessage.Controls.Add(lblMessageNomeObservacoes);
                    pnlMessage.Controls.Add(lblMessageTextStatus);
                    pnlMessage.Controls.Add(pnlMessageDados);
                    // pnlMessage.Controls.Add(pnlimageEd);


                    if (chamado.Status != "Cancelado" && chamado.Status != "Concluido")
                    {

                        pnlMessage.Controls.Add(pnlimageDeletar);

                        pnlimageDeletar.Left = pnlMessage.Width - (pnlimageDeletar.Width + 20);

                        pnlimageDeletar.Top = 5;

                    }

                    // Define a posição horizontal
                    //lblMessage.Left = 120;
                    // pnlimageEd.Left = pnlMessage.Width - (pnlimageEd.Width + 20);
                    lblMessageid.Left = 20;

   
                    lblMessageDataAbertura.Left = pnlMessage.Width - (lblMessageDataAbertura.Width + 600);
                    lblMessageDataAbertura.Top = 0;

                    lblMessagStatus.Left = 500;
                    lblMessagStatus.Top = 25;

                    lblMessagePrioridade.Left = lblMessageTextStatus.Width + 15;
                    lblMessagePrioridade.Top = 50;


                    lblMessageTipoProblema.Left = 25;
                    lblMessageTipoProblema.Top = 80;

                    lblMessageDescrição.Left = 25;
                    lblMessageDescrição.Top = 110;

                    // lblMessageSetorSolicitante.Left = 25;
                    //lblMessageSetorSolicitante.Top = 30;

                    // lblMessageNomeSolicitante.Left = 200;
                    //lblMessageEmailSolicitante.Left = 300;
                    // lblMessageNomeTelefoneSolicitante.Left = 500;
                    lblMessageNomeDataAtendimento.Left = pnlMessage.Width - (lblMessageDataAbertura.Width + 600);
                    lblMessageNomeDataAtendimento.Top = 30;


                    lblMessageNomeSolucaoAplicada.Left = 700;
                    lblMessageNomeSolucaoAplicada.Top = 50;

                    lblMessageNomeTempoResolucao.Left = 700;
                    lblMessageNomeTempoResolucao.Top = 80;

                    lblMessageNomeDataFechamento.Left = pnlMessage.Width - (lblMessageDataAbertura.Width + 600);
                    lblMessageNomeDataFechamento.Top = 60;


                    lblMessageNomeObservacoes.Left = 700;
                    lblMessageNomeObservacoes.Top = 110;

                    lblMessageTextStatus.Left = 25;
                    lblMessageTextStatus.Top = 50;

                    pnlMessageDados.Top = 200;

                    // Adiciona o painel ao formulário


                    pnlMessage.MouseEnter += new EventHandler(PnlMessage_MouseEnter);
                    pnlMessage.MouseLeave += new EventHandler(PnlMessage_MouseLeave);

                    pnlimageDeletar.Click += new EventHandler(pnlimageDeletar_Click);




                    // Também adiciona aos controles internos (Label, etc.)
                    foreach (Control ctrl in pnlMessage.Controls)
                    {
                        ctrl.MouseEnter += new EventHandler(PnlMessage_MouseEnter);
                        ctrl.MouseLeave += new EventHandler(PnlMessage_MouseLeave);
                    }

                    foreach (Control ctrl2 in pnlimageDeletar.Controls)

                    {

                        ctrl2.Click += new EventHandler(pnlimageDeletar_Click);

                    }


                    // Adiciona o painel ao formulário
                    flpChat.Controls.Add(pnlMessage);
                    flpChat.ScrollControlIntoView(pnlMessage);

                }

                leitor.Close();
            }

        
        }

        private void pnlimageDeletar_Click(object sender, EventArgs e)
        {
            // Pega o painel clicado
            Panel painel = (Panel)sender;
            int idChamado = (int)painel.Tag;
            string emailAtual = emailUsuarioAtual; // ou o e-mail logado
            var popup = new PopUpDeletarChamado(idChamado, emailAtual, this);
            popup.ShowDialog();
        }




        // Quando o mouse entra no painel
        private void PnlMessage_MouseEnter(object sender, EventArgs e)
        {
            Panel painel = sender as Panel;

            // Se o painel é nulo, sai
            if (painel == null)
                return; painel.BackColor = Color.Gray; // cor ao passar o mouse

            // Se for um painel dentro de outro painel, ignora
            if (painel.Parent is Panel)
                return; painel.BackColor = Color.Gray;


        }

        private void PnlMessage_MouseLeave(object sender, EventArgs e)
        {
            Panel painel = sender as Panel;


            // Se o painel é nulo, sai
            if (painel == null)
                return; painel.BackColor = Color.FromArgb(30, 30, 30); // volta à cor original

            // Se for um painel dentro de outro painel, ignora
            if (painel.Parent is Panel)
                return; painel.BackColor = Color.FromArgb(30, 30, 30);


        }


        public int ContarChamados()
        {
            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
            string query = "SELECT COUNT(*) FROM Chamados WHERE EmailSolicitante = @Email";


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();




                using (SqlCommand cmd = new SqlCommand(query, conn))


                {
                    //cmd.Parameters.AddWithValue("@Email", email);
                    //cmd.Parameters.AddWithValue("@Senha", senha); // Ideal: senha deve estar criptografada

                    int count = (int)cmd.ExecuteScalar();
                    return count;
                }


            }
        }
        public int ContarNovosChamados()
        {

            
            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
            string query = "SELECT COUNT(*) AS TotalChamadosMedia\r\nFROM Chamados\r\nWHERE Status = 'Aberto' AND  EmailSolicitante = @Email";
        

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();




                using (SqlCommand cmd = new SqlCommand(query, conn))


                {
                    cmd.Parameters.AddWithValue("@Email", label2.Text);
                    //cmd.Parameters.AddWithValue("@Email", email);
                    //cmd.Parameters.AddWithValue("@Senha", senha); // Ideal: senha deve estar criptografada

                    int count = (int)cmd.ExecuteScalar();
                    return count;
                }


            }


        }
       
           
          
       

                
                

        



        private void BtNotificaçõesOpções_Click(object sender, EventArgs e)
        {
            this.Close();
            TelaDeNotificações novaTelaNotificações = new TelaDeNotificações();
            novaTelaNotificações.Show();
        }

        private void BtChamadasOpções_Click(object sender, EventArgs e)
        {

        }

        private void flpChat_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PnChat_Paint(object sender, PaintEventArgs e)
        {

        }
        class Indice1 {

            public Indice1() 
            
            { 
            
            
            
            }

        }


        private void button2_Click(object sender, EventArgs e)
        {
            // número digitado (posição do painel)
            int indiceProcurado;

            if (!int.TryParse(TbEmailLogin.Text, out indiceProcurado))
            {
                MessageBox.Show("Digite um número válido para a posição.");
                return;
            }

            // Corrige caso o usuário digite 1, mas o índice comece em 0
            indiceProcurado -= 1;

            // Verifica se o índice é válido
            if (indiceProcurado < 0 || indiceProcurado >= flpChat.Controls.Count)
            {
                MessageBox.Show("Posição fora do intervalo.");
                return;
            }

            // Percorre todos os painéis e altera cor
            for (int i = 0; i < flpChat.Controls.Count; i++)
            {
                if (flpChat.Controls[i] is Panel painel)
                {
                    if (i == indiceProcurado)
                    {
                        painel.BackColor = Color.Gray; // painel selecionado
                        flpChat.ScrollControlIntoView(painel); // rola até ele
                    }
                    else
                    {
                        painel.BackColor = Color.FromArgb(30, 30, 30); // outros
                    }
                }
            }
        }


        private void TbEmailLogin_TextChanged(object sender, EventArgs e)
        {
     
            

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            flpChat.Controls.Clear();
            //Conta Novoretorno = new Conta(ContarNovosFiltrados());
           // Novoretorno.RetornoChamadosFiltrado();
            AddMessage(ContarChamados(), true);
        }

        public void UpdateChamados(string status,int tag, DateTime DataAtendimento)
        {
            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
            string query = "UPDATE Chamados SET Status = @Status, DataAtendimento = @DataAtendimento, VisualizaçãoNotificação = 0  WHERE IdChamado = @ID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();


                TelaDeChamados nn = new TelaDeChamados();

                using (SqlCommand cmd = new SqlCommand(query, conn))


                {
                    cmd.Parameters.AddWithValue("ID", tag);
                    cmd.Parameters.AddWithValue("@STATUS", status);
                    cmd.Parameters.AddWithValue("@DataAtendimento", DataAtendimento);


                    cmd.ExecuteScalar();
                  
                }

            }
        }

        private void TbEmailLogin_Click(object sender, EventArgs e)
        {
            TbEmailLogin.Clear();
        }

        private void PnOpçõesChat_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BtPerfilOpções_Click(object sender, EventArgs e)
        {
            this.Close();
            TelaDePerfil Perfil = new TelaDePerfil();
            Perfil.Show();
        }

        private void TelaDeChamados_Load(object sender, EventArgs e)
        {

        }

        private void TelaDeChamados_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
              
                Sql Busca = new Sql(dados.email, dados.senha);

                Busca.SqlLogado(dados.email, dados.senha);
                Busca.AtualizarLogado(0);

            }
        }
    }
} 

