using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static NewBytin.TelaChat;
using static NewBytin.TelaDeLogin;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NewBytin
{
    public partial class TelaAdmInicial : Form
    {
        private string emailUsuarioAtual;
        public TelaAdmInicial()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.SqlLogado(dados.email, dados.senha);
            label1.Text = Busca.nomeRetornado;
            label2.Text = Busca.emailRetornado;
            RetornoChamados(Busca.emailRetornado);
           
            label5.Text = (String)ContarNovosChamadosADM().ToString();

            if (ContarNovosChamadosADM() > 0)
            {
                label5.Text = ContarNovosChamadosADM().ToString();
            }
            else { label5.Visible = false; }

            
        }

        private void TelaAdmInicial_Load(object sender, EventArgs e)
        {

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
       
        public void AtualizarChamados(string emailUsuario)
        {
            flpChatADM.Controls.Clear();  // limpa os painéis existentes
            RetornoChamados(emailUsuario); // recria os painéis do usuário específico
        }


        public void RetornoChamados(string emailUsuario)
        {


            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";

            using (SqlConnection conexao = new SqlConnection(connectionString))
            {
                conexao.Open();

                string query = @"
            SELECT 
                ROW_NUMBER() OVER (ORDER BY IdChamado DESC) AS NumeroOrdem, * 
            FROM Chamados WHERE TecnicoEmail = @Email";

                SqlCommand cmd = new SqlCommand(query, conexao);
                cmd.Parameters.AddWithValue("@Email", emailUsuario);
                SqlDataReader leitor = cmd.ExecuteReader();

                // Limpa o painel de chamados
                 flpChatADM.Controls.Clear();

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
                    flpChatADM.Controls.Add(lblVazio);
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





                    // Cria o Label da mensagem
                    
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
                    Label lblMessageTextNUsuario = new Label();
                    Label lblMessageTextADM = new Label();
                    Label lblMessageSemInteração = new Label();

                    //lblMessageSemInteração
                    lblMessageSemInteração.Text = "Aguardando interação do técnico";
                    lblMessageSemInteração.Size = new Size(800, 100);
                    lblMessageSemInteração.Visible = true;
                    lblMessageSemInteração.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageSemInteração.Padding = new Padding(10);
                    lblMessageSemInteração.BackColor = Color.Transparent;
                    lblMessageSemInteração.ForeColor = Color.White;
                    lblMessageSemInteração.Font = new Font("Segoe UI", 8);
                    lblMessageSemInteração.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageSemInteração.AutoSize = true;

                    //NomeUsuario
                    lblMessageTextNUsuario.Text = chamado.NomeSolicitante ;
                    lblMessageTextNUsuario.Size = new Size(800, 100);
                    lblMessageTextNUsuario.Visible = true;
                    lblMessageTextNUsuario.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageTextNUsuario.Padding = new Padding(10);
                    lblMessageTextNUsuario.BackColor = Color.Transparent;
                    lblMessageTextNUsuario.ForeColor = Color.White;
                    lblMessageTextNUsuario.Font = new Font("Segoe UI", 8);
                    lblMessageTextNUsuario.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageTextNUsuario.AutoSize = true;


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
                    pnlMessage.Height = 200;
                    pnlMessage.Tag = chamado.IdChamado;

                    Panel pnlMessageDados = new Panel();
                    pnlMessageDados.Width = 250; // espaço total disponível
                    pnlMessageDados.Padding = new Padding(0);
                    pnlMessageDados.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
                    pnlMessageDados.BackColor = Color.Black;
                    pnlMessageDados.BorderStyle = BorderStyle.Fixed3D;
                    pnlMessageDados.Height = 50;
                    pnlMessageDados.Enabled = false;

                  

                    Panel pnlimage = new Panel();
                    pnlimage.Padding = new Padding(5);
                    pnlimage.MaximumSize = new Size(40, 40);
                    pnlimage.BackgroundImage = Image.FromFile(BuscarFoto(chamado.EmailSolicitante));
                    pnlimage.BackgroundImageLayout = ImageLayout.Stretch;
         

                    Panel pnlimageAnalise = new Panel();
                    pnlimageAnalise.Padding = new Padding(5);
                    pnlimageAnalise.MaximumSize = new Size(20, 20);
                     pnlimageAnalise.BackgroundImage = Image.FromFile("E:\\forward.png");
                    pnlimageAnalise.BackgroundImageLayout = ImageLayout.Stretch;
                    pnlimageAnalise.Tag = chamado.IdChamado;



                    Panel pnlimageConclusao = new Panel();
                    pnlimageConclusao.Padding = new Padding(5);
                    pnlimageConclusao.MaximumSize = new Size(20, 20);
                    pnlimageConclusao.BackgroundImage = Image.FromFile("E:\\check-mark.png");
                    pnlimageConclusao.BackgroundImageLayout = ImageLayout.Stretch;
                    pnlimageConclusao.Tag = chamado.IdChamado;



                    Panel pnlimageChat = new Panel();
                    pnlimageChat.Padding = new Padding(5);
                    pnlimageChat.MaximumSize = new Size(20, 20);
                    pnlimageChat.BackgroundImage = Image.FromFile("E:\\comments.png");
                    pnlimageChat.BackgroundImageLayout = ImageLayout.Stretch;
                    pnlimageChat.Tag = chamado.IdChamado;

                    Panel pnlDivisao = new Panel();
                    pnlDivisao.Width = 5; // espaço total disponível
                    pnlDivisao.Padding = new Padding(0);
                    pnlDivisao.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
                    pnlDivisao.BackColor = Color.White;
                    pnlDivisao.BorderStyle = BorderStyle.Fixed3D;
                    pnlDivisao.Height = 150;
                    pnlDivisao.Enabled = false;




                    // Alinha à esquerda ou à direita

                    lblMessageTextNUsuario.Anchor = AnchorStyles.Top;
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
                    pnlMessageDados.Controls.Add(pnlimage);
                    pnlMessage.Controls.Add(lblMessageid);
                    pnlMessage.Controls.Add(lblMessagStatus);
                    pnlMessage.Controls.Add(lblMessagePrioridade);
                    pnlMessage.Controls.Add(pnlDivisao);
                    pnlMessage.Controls.Add(lblMessageTipoProblema);
                    pnlMessage.Controls.Add(lblMessageDescrição);
                    pnlMessageDados.Controls.Add(lblMessageTextNUsuario);
                   
                    pnlMessage.Controls.Add(lblMessageTextStatus);
                    pnlMessage.Controls.Add(pnlMessageDados);

                    if (chamado.Status == "Aberto") { pnlMessage.Controls.Add(pnlimageAnalise); } else if (chamado.Status == "Em Análise") { pnlMessage.Controls.Add(pnlimageConclusao); }
                        
                   

                    pnlMessage.Controls.Add(pnlimageChat);

                    Sql Busca = new Sql(dados.email, dados.senha);
                    Busca.SqlLogado(dados.email, dados.senha);


                    if (chamado.Status == "Concluído")
                    {
                        pnlMessage.Controls.Add(lblMessageNomeSolucaoAplicada);
                        pnlMessage.Controls.Add(lblMessageNomeTempoResolucao);
                        pnlMessage.Controls.Add(lblMessageNomeObservacoes);

                    }
                    else if (chamado.Status != "Concluído") { pnlMessage.Controls.Add(lblMessageSemInteração); }




                    lblMessageid.Left = 20;
                    pnlDivisao.Top = 40;
                    pnlDivisao.Left = pnlMessage.Width / 2;

                    lblMessageDataAbertura.Left = pnlMessage.Width - (lblMessageDataAbertura.Width + 600);
                    lblMessageDataAbertura.Top = 0;

                    lblMessagStatus.Left = 0;
                    lblMessagStatus.Top = pnlMessage.Height - (lblMessagStatus.Height + 5);

                    lblMessagePrioridade.Left = lblMessageTextStatus.Width + 15;
                    lblMessagePrioridade.Top = 50;


                    lblMessageTipoProblema.Left = 25;
                    lblMessageTipoProblema.Top = 80;

                    lblMessageDescrição.Left = 25;
                    lblMessageDescrição.Top = 110;

                 
                    lblMessageNomeDataAtendimento.Left = pnlMessage.Width - (lblMessageDataAbertura.Width + 600);
                    lblMessageNomeDataAtendimento.Top = 30;


                    lblMessageNomeSolucaoAplicada.Left = pnlDivisao.Location.X + 40;
                    lblMessageNomeSolucaoAplicada.Top = 50;

                    lblMessageNomeTempoResolucao.Left = pnlDivisao.Location.X + 40;
                    lblMessageNomeTempoResolucao.Top = 80;

                    lblMessageNomeDataFechamento.Left = pnlMessage.Width - (lblMessageDataAbertura.Width + 600);
                    lblMessageNomeDataFechamento.Top = 60;


                    lblMessageNomeObservacoes.Left = pnlDivisao.Location.X + 40;
                    lblMessageNomeObservacoes.Top = 110;

                    lblMessageTextStatus.Left = 25;
                    lblMessageTextStatus.Top = 50;

                    pnlimage.Left = 5;
                    pnlimage.Top = 5;


                    pnlMessageDados.Top = 40;
                    pnlMessageDados.Left = 500;



                  






                    lblMessageTextNUsuario.Top = pnlMessageDados.Height / 2 - 20;
                    lblMessageTextNUsuario.Left = (pnlimage.Width + pnlimage.Location.X) + 10;

                    




                    lblMessageTextADM.Top = pnlMessageDados.Height / 2 - 20;
                    lblMessageTextADM.Left = (pnlimage.Width + pnlimage.Location.X) + 10;


                    pnlimageAnalise.Top = 5;
                    pnlimageAnalise.Left = pnlMessage.Width - 25;

                    pnlimageConclusao.Top = 5;
                    pnlimageConclusao.Left = pnlMessage.Width - 25;
                   


                    pnlimageChat.Top = 40;
                    pnlimageChat.Left = pnlMessage.Width - 25;

                    lblMessageSemInteração.Left = pnlDivisao.Location.X + 40;
                    lblMessageSemInteração.Top = 50;

                    // Adiciona o painel ao formulário


                    pnlMessage.MouseEnter += new EventHandler(PnlMessage_MouseEnter);
                    pnlMessage.MouseLeave += new EventHandler(PnlMessage_MouseLeave);

                    pnlimageAnalise.Click += new EventHandler(pnlimageAnalise_Click);
                    pnlimageChat.Click += new EventHandler(pnlimageChat_Click);


                    pnlimageConclusao.Click += new EventHandler(pnlimageConclusao_Click);




                    // Também adiciona aos controles internos (Label, etc.)
                    foreach (Control ctrl in pnlMessage.Controls)
                    {
                        ctrl.MouseEnter += new EventHandler(PnlMessage_MouseEnter);
                        ctrl.MouseLeave += new EventHandler(PnlMessage_MouseLeave);
                    }



                   


                    // Adiciona o painel ao formulário
                    flpChatADM.Controls.Add(pnlMessage);
                    flpChatADM.ScrollControlIntoView(pnlMessage);

                }

                leitor.Close();
            }


        }



        private void pnlimageAnalise_Click(object sender, EventArgs e)
        {



            Panel painel = (Panel)sender;

            int idChamado = (int)painel.Tag;




                DateTime dataAtual = DateTime.Today;
                TelaDeChamados puxar = new TelaDeChamados();

                puxar.UpdateChamados("Em Análise", idChamado, dataAtual);

                flpChatADM.Controls.Clear();
                Sql Busca = new Sql(dados.email, dados.senha);
                Busca.SqlLogado(dados.email, dados.senha);
                RetornoChamados(Busca.emailRetornado);

                MessageBox.Show("O chamado selecionado foi alterado para 'Em Análise'");



        



        }

        private void pnlimageConclusao_Click(object sender, EventArgs e)
        {



            Panel painel = (Panel)sender;
            int idChamado = (int)painel.Tag;
            string emailAtual = emailUsuarioAtual; // ou o e-mail logado
            var popup = new TelaConclusaoChamado(idChamado, emailAtual, this);
            popup.ShowDialog();




            





        }

        private void pnlimageChat_Click(object sender, EventArgs e)
        {

            
          
         



        }


        // Quando o mouse entra no painel
        private void PnlMessage_MouseEnter(object sender, EventArgs e)
        {
            Panel painel = sender as Panel;

            // Se o painel é nulo, sai
            if (painel == null)
                return; painel.BackColor = Color.Gray; // cor ao passar o mouse

            // Se for um painel dentro de outro painel, ignora
           

            


        }

        private void PnlMessage_MouseLeave(object sender, EventArgs e)
        {
            Panel painel = sender as Panel;


            // Se o painel é nulo, sai
            if (painel == null)
                return; painel.BackColor = Color.FromArgb(30, 30, 30); // volta à cor original

            // Se for um painel dentro de outro painel, ignora
           


        }

        private void BtOpçõesSair_Click(object sender, EventArgs e)
        {
            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.SqlLogado(dados.email, dados.senha);

            Busca.AtualizarLogado(0);

            TelaDeLogin NovatelaLogin = Application.OpenForms["TelaDeLogin"] as TelaDeLogin;
            NovatelaLogin.Show();

            Busca.AtualizarLogado(0);

            this.Close();

        }

        private void BtMensagensOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.White;
            BtPerfis.ForeColor = Color.DimGray;
            BtChatCliente.ForeColor = Color.DimGray;
           
            panel3.Location = new Point(panel3.Location.X, 82);
        }

        private void BtChamadasOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtPerfis.ForeColor = Color.White;
            BtChatCliente.ForeColor = Color.DimGray;
      
            panel3.Location = new Point(panel3.Location.X, 124);
        }

        private void BtNotificaçõesOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtPerfis.ForeColor = Color.DimGray;
            BtChatCliente.ForeColor = Color.White;
 
            panel3.Location = new Point(panel3.Location.X, 168);
        }


        public int ContarNovosChamadosADM()
        {
            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
            string query = "SELECT COUNT(*) AS TotalChamadosMedia\r\nFROM Chamados\r\nWHERE Status = 'Aberto' AND  TecnicoEmail = @Email";


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();




                using (SqlCommand cmd = new SqlCommand(query, conn))


                {
                    cmd.Parameters.AddWithValue("@Email", label2.Text);
                  

                    int count = (int)cmd.ExecuteScalar();
                    return count;
                }


            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            int indiceProcurado;

            if (!int.TryParse(TbBuscaId.Text, out indiceProcurado))
            {
                MessageBox.Show("Digite um número válido para a posição.");
                return;
            }

            // Corrige caso o usuário digite 1, mas o índice comece em 0
            indiceProcurado -= 1;

            // Verifica se o índice é válido
            if (indiceProcurado < 0 || indiceProcurado >= flpChatADM.Controls.Count)
            {
                MessageBox.Show("Posição fora do intervalo.");
                return;
            }

            // Percorre todos os painéis e altera cor
            for (int i = 0; i < flpChatADM.Controls.Count; i++)
            {
                if (flpChatADM.Controls[i] is Panel painel)
                {
                    if (i == indiceProcurado)
                    {
                        painel.BackColor = Color.Gray; // painel selecionado
                        flpChatADM.ScrollControlIntoView(painel); // rola até ele
                    }
                    else
                    {
                        painel.BackColor = Color.FromArgb(30, 30, 30); // outros
                    }
                }
            }
            TbBuscaId.Text = "Buscar pelo número do chamado";

        }

        private void TbEmailLogin_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void TbBuscaId_MouseLeave(object sender, EventArgs e)
        {
           
        }

        private void TbBuscaId_Click(object sender, EventArgs e)
        {
            TbBuscaId.Clear();
        }

        public string BuscarFoto(string EmailUsuario)
        {

            string retorno;
            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
            string query = "SELECT FotoPerfil FROM Logigg WHERE Email = @Email";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", EmailUsuario);

                    object resultado = cmd.ExecuteScalar();

                    if (resultado == DBNull.Value || resultado == null)
                    {
                        retorno = @"E:\user.png"; // Caminho padrão
                    }
                    else
                    {
                        retorno = resultado.ToString();
                    }
                }
            }

            return retorno;

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void BtChamadasOpções_Click(object sender, EventArgs e)
        {

            this.Close();
            TelaDeGerenciarPerfis gerenciar = new TelaDeGerenciarPerfis();
            gerenciar.Show();
        }

        private void BtNotificaçõesOpções_Click(object sender, EventArgs e)
        {

            this.Close();
            TelaChatComclienteAll gerenciar = new TelaChatComclienteAll();
            gerenciar.Show();

        }
    }
}
