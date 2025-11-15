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
    public partial class TelaDeNotificações : Form
    {
        private string emailUsuarioAtual;
      
        public TelaDeNotificações()
        {


            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
  


            // Atualiza contador de chamados
            TelaDeChamados contarNovosChamado = new TelaDeChamados();
            if (contarNovosChamado.ContarNovosChamados() > 0)
            {
                label3.Text = contarNovosChamado.ContarNovosChamados().ToString();
            }
            else { label3.Visible = false; }

            // Busca informações do usuário logado
            Sql busca = new Sql(dados.email, dados.senha);
            busca.SqlLogado(dados.email, dados.senha);
            busca.AtualizarLogado(1);
            flpChat.AutoScrollPosition = new Point(0, 0);
            label1.Text = busca.nomeRetornado;
            label2.Text = busca.emailRetornado;
            emailUsuarioAtual = busca.emailRetornado;

            if (busca.FotoPerfil == null)
            {
            }
            else
            {
                panel5.BackgroundImage = Image.FromFile(busca.FotoPerfil);
            }

            RetornoChamados(busca.emailRetornado);

            if (flpChat.Controls.Count <= 1)

            { label5.Visible = true; }
                

        }

        private void TelaDeNotificações_Load(object sender, EventArgs e)
        {

        }

        private void BtMensagensOpções_Click(object sender, EventArgs e)
        {
            this.Hide();
            TelaChat novaTelaChat = Application.OpenForms["TelaChat"] as TelaChat;
            if (novaTelaChat == null)
                novaTelaChat = new TelaChat();
            novaTelaChat.Show();
        }

        private void BtPerfilOpções_Click(object sender, EventArgs e)
        {
            this.Close();
            TelaDePerfil Perfil = new TelaDePerfil();
            Perfil.Show();
        }

        private void BtChamadasOpções_Click(object sender, EventArgs e)
        {
            this.Hide();
            TelaDeChamados NovatelaChamados = new TelaDeChamados();
            NovatelaChamados.Show();
        }

        private void BtOpçõesSair_Click(object sender, EventArgs e)
        {
            Sql Busca = new Sql(dados.email,dados.senha);
            Busca.AtualizarLogado(0);

          

            TelaDeLogin NovatelaLogin = Application.OpenForms["TelaDeLogin"] as TelaDeLogin;
            NovatelaLogin.Show();
            this.Close();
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
    WHERE EmailSolicitante = @Email AND VisualizaçãoNotificação = 0";





                SqlCommand cmd = new SqlCommand(query, conexao);
                cmd.Parameters.AddWithValue("@Email", emailUsuario);
                SqlDataReader leitor = cmd.ExecuteReader();

                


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
                    Label lblMessagStatus = new Label();
                    Label lblMessagePrioridade = new Label();
                    Label lblMessageTipoProblema = new Label();
                    Label lblMessageDescrição = new Label();
                    Label lblMessageNomeSolucaoAplicada = new Label();
                    Label lblMessageNomeTempoResolucao = new Label();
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
                    lblMessageid.Text = "Chamado N: " + chamado.IdChamado;
                    lblMessageid.Size = new Size(800, 100);
                    lblMessageid.Visible = true;
                    lblMessageid.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageid.Padding = new Padding(10);
                    lblMessageid.BackColor = Color.Transparent;
                    lblMessageid.ForeColor = Color.White;
                    lblMessageid.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                    lblMessageid.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageid.AutoSize = true;

                 

                    //Status
                    lblMessagStatus.Text = chamado.Status;
                    lblMessagStatus.Size = new Size(800, 100);
                    lblMessagStatus.Visible = true;
                    lblMessagStatus.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessagStatus.Padding = new Padding(10);
                    lblMessagStatus.BackColor = Color.Transparent;
                    lblMessagStatus.Enabled = true;
                    lblMessagStatus.Font = new Font("Segoe UI", 15);
                    lblMessagStatus.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessagStatus.ForeColor = Color.Orange;
                    lblMessagStatus.AutoSize = true;

                 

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
                  
               
                    //TecnicoResponsavel
                    lblMessageNomeTecnico.Text = "Técnico: " + chamado.TecnicoResponsavel;
                    lblMessageNomeTecnico.Size = new Size(800, 100);
                    lblMessageNomeTecnico.Visible = true;
                    lblMessageNomeTecnico.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblMessageNomeTecnico.Padding = new Padding(10);
                    lblMessageNomeTecnico.BackColor = Color.Transparent;
                    lblMessageNomeTecnico.ForeColor = Color.White;
                    lblMessageNomeTecnico.TextAlign = ContentAlignment.MiddleLeft;
                    lblMessageNomeTecnico.AutoSize = true;
              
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
                    pnlMessage.Height = 80;
                    pnlMessage.Tag = chamado.IdChamado;

                

                    // Panel pnlimageEd = new Panel();
                    // pnlimageEd.Padding = new Padding(5);
                    // pnlimageEd.MaximumSize = new Size(20, 20);
                    // pnlimage.BackgroundImage = isUser ? Image.FromFile("C:\\Users\\4886224\\Downloads\\user.png") : Image.FromFile("C:\\Users\\4886224\\Downloads\\robot-assistant.png");
                    //pnlimage.BackgroundImage = isUser ? Image.FromFile("C:\\Users\\igor2\\Downloads\\Picture1.png") : Image.FromFile("C:\\Users\\igor2\\Downloads\\Picture2.png");
                    //pnlimageEd.BackgroundImage = Image.FromFile("C:\\Users\\4886224\\Downloads\\edit.png");
                    //pnlimageEd.BackgroundImageLayout = ImageLayout.Stretch;


             


                    // Alinha à esquerda ou à direita

                    lblMessage.Anchor = AnchorStyles.Top;
                    lblMessageid.TextAlign = ContentAlignment.MiddleRight;
               
                    lblMessagStatus.TextAlign = ContentAlignment.MiddleRight;
                    lblMessagePrioridade.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageTipoProblema.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageDescrição.TextAlign = ContentAlignment.MiddleRight;
             
                    lblMessageNomeSolucaoAplicada.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageNomeTempoResolucao.TextAlign = ContentAlignment.MiddleRight;
                  
                    lblMessageNomeObservacoes.TextAlign = ContentAlignment.MiddleRight;
                    lblMessageNomeObservacoes.TextAlign = ContentAlignment.MiddleRight;


                    // Adiciona o Label ao painel
                    //pnlMessage.Controls.Add(pnlimage);
                    //pnlMessage.Controls.Add(lblMessage);
                    pnlMessage.Controls.Add(lblMessageid);
                
             
                 

                    pnlMessage.Controls.Add(lblMessageTipoProblema);
                    pnlMessage.Controls.Add(lblMessageDescrição);
                    //pnlMessage.Controls.Add(lblMessageSetorSolicitante);
                    //pnlMessage.Controls.Add(lblMessageNomeSolicitante);
                    //pnlMessage.Controls.Add(lblMessageEmailSolicitante);
                    //pnlMessage.Controls.Add(lblMessageNomeTelefoneSolicitante);
             
                    pnlMessage.Controls.Add(lblMessageNomeSolucaoAplicada);
                    pnlMessage.Controls.Add(lblMessageNomeTempoResolucao);
                 
                    pnlMessage.Controls.Add(lblMessageNomeObservacoes);
              
                    pnlMessage.Controls.Add(lblMessagStatus);

                    // pnlMessage.Controls.Add(pnlimageEd);



                    // Define a posição horizontal
                    //lblMessage.Left = 120;
                    // pnlimageEd.Left = pnlMessage.Width - (pnlimageEd.Width + 20);
                    lblMessageid.Left = 20;

                    lblMessagStatus.Left = pnlMessage.Width - lblMessagStatus.Width;
                    lblMessagStatus.Top = 10;

                 


                    lblMessageTipoProblema.Left = lblMessageid.Width + 20;
                    lblMessageTipoProblema.Top = 10;

                    lblMessageDescrição.Left = lblMessageTipoProblema.Location.X + lblMessageTipoProblema.Width + 400;
                    lblMessageDescrição.Top = 10;

                    // lblMessageSetorSolicitante.Left = 25;
                    //lblMessageSetorSolicitante.Top = 30;

                    // lblMessageNomeSolicitante.Left = 200;
                    //lblMessageEmailSolicitante.Left = 300;
                    // lblMessageNomeTelefoneSolicitante.Left = 500;
     
                    lblMessageNomeSolucaoAplicada.Left = lblMessageid.Width + 20;
                    lblMessageNomeSolucaoAplicada.Top = 40;

                    lblMessageNomeTempoResolucao.Left = lblMessageTipoProblema.Location.X + lblMessageTipoProblema.Width + 400;
                    lblMessageNomeTempoResolucao.Top = 40;

                    lblMessageNomeObservacoes.Left = lblMessageDescrição.Location.X + lblMessageDescrição.Width + 300;
                    lblMessageNomeObservacoes.Top = 10;


          

                    // Adiciona o painel ao formulário


                    pnlMessage.MouseEnter += new EventHandler(PnlMessage_MouseEnter);
            

            




                    // Também adiciona aos controles internos (Label, etc.)
                    foreach (Control ctrl in pnlMessage.Controls)
                    {
                        ctrl.MouseEnter += new EventHandler(PnlMessage_MouseEnter);
                
                    }

                

                    // Adiciona o painel ao formulário
                    flpChat.Controls.Add(pnlMessage);
                    flpChat.ScrollControlIntoView(pnlMessage);

                }

                leitor.Close();
            }


        }

      



        // Quando o mouse entra no painel
        private void PnlMessage_MouseEnter(object sender, EventArgs e)
        {
            Panel painel = sender as Panel;
            
            // Se o painel é nulo, sai
            if (painel == null)
                return; painel.BackColor = Color.Gray; 
           AtualizarChamado((int)painel.Tag); // cor ao passar o mouse

            // Se for um painel dentro de outro painel, ignora
            if (painel.Parent is Panel)
                return; painel.BackColor = Color.Gray;


        }
        private void AtualizarChamado(int id)
        {
            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
            string query = "UPDATE Chamados SET VisualizaçãoNotificação = 'true' WHERE IdChamado = @ID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                       

                        int linhasAfetadas = cmd.ExecuteNonQuery();

                        if (linhasAfetadas > 0)
                        {
                        

                            // Atualiza a tela principal filtrando pelo email
                       

                           
                        }
                        else
                        {
                           
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar chamado: " + ex.Message);
            }
        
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

        private void TelaDeNotificações_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
               
                Sql Busca = new Sql(dados.email, dados.senha);

                Busca.AtualizarLogado(0);

            }
        }
    }
}
