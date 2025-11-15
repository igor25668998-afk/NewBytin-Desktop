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
    public partial class TelaChatComclienteAll : Form
    {
        public TelaChatComclienteAll()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.SqlLogado(dados.email, dados.senha);
            label1.Text = Busca.nomeRetornado;
            label2.Text = Busca.emailRetornado;
            
           RetornoChamados();



        }

        private void panel3_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtPerfis.ForeColor = Color.DimGray;
            BtChatCliente.ForeColor = Color.White;

            panel3.Location = new Point(panel3.Location.X, 164);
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

        private void BtPerfis_Click(object sender, EventArgs e)
        {
            this.Close();
            TelaDeGerenciarPerfis gerenciar = new TelaDeGerenciarPerfis();
            gerenciar.Show();
        }

        private void TelaChatComclienteAll_Load(object sender, EventArgs e)
        {

        }
        public class Chats
        {
            public int Id { get; set; }
            public string titulo { get; set; }
            public int chamado { get; set; }
            public string usuario { get; set; }
            public string adm { get; set; }
            public string UltimaMnsagem { get; set; }


        }
        private void AddMessage(int conta, bool isUser)
        {
        }
        public void AtualizarChamados(string emailUsuario)
        {
            //flpChatADMUsuarios.Controls.Clear();  // limpa os painéis existentes
            //RetornoChamados(emailUsuario); // recria os painéis do usuário específico
        }


        public void RetornoChamados()
        {
         
           

            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";

            using (SqlConnection conexao = new SqlConnection(connectionString))
            {
                conexao.Open();

                string query = "SELECT * FROM Conversations";

                SqlCommand cmd = new SqlCommand(query, conexao);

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
                    Chats chat = new Chats()
                  

                    {
                        Id = Convert.ToInt32(leitor["ConversationId"]),
                        titulo = leitor["Title"].ToString(),
                        chamado = Convert.ToInt32(leitor["ChamadoId"]),
                        usuario = leitor["Usuario"].ToString(),
                        adm = leitor["Adm"].ToString()
                        
                    };

                    //for (int i = 1; i <= conta; i++) {
                    
                  ;
                    // Cria o Label da mensagem
                    Label lblTitulo = new Label();
                    Label lblChamado = new Label();
                    Label lblUsuario = new Label();
                    Label lblAdm = new Label();
                    Label lblId = new Label();
                    Label UltimaMensagem = new Label();

                    //UltimaMensagem
                    UltimaMensagem.Text = "Meu computador uma falah, pode me ajudar? " + chat.usuario;
                    UltimaMensagem.Size = new Size(800, 100);
                    UltimaMensagem.Visible = true;
                    UltimaMensagem.MaximumSize = new Size(5000, 3000); // largura máxima
                    UltimaMensagem.BackColor = Color.Transparent;
                    UltimaMensagem.ForeColor = Color.Gray;
                    UltimaMensagem.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                    UltimaMensagem.TextAlign = ContentAlignment.MiddleLeft;
                    UltimaMensagem.AutoSize = true;

                    //id
                    lblId.Text = chat.Id.ToString();
                    lblId.Size = new Size(800, 100);
                    lblId.Visible = true;
                    lblId.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblId.BackColor = Color.Transparent;
                    lblId.ForeColor = Color.White;
                    lblId.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                    lblId.TextAlign = ContentAlignment.MiddleLeft;
                    lblId.AutoSize = true;

                    //titulo
                    lblTitulo.Text = chat.titulo;
                    lblTitulo.Size = new Size(800, 100);
                    lblTitulo.Visible = true;
                    lblTitulo.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblTitulo.BackColor = Color.Transparent;
                    lblTitulo.ForeColor = Color.White;
                    lblTitulo.Font = new Font("Segoe UI", 6);
                    lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
                    lblTitulo.AutoSize = true;

                    //idchamado
                    lblChamado.Text = chat.chamado.ToString();
                    lblChamado.Size = new Size(800, 100);
                    lblChamado.Visible = true;
                    lblChamado.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblChamado.BackColor = Color.Transparent;
                    lblChamado.Font = new Font("Segoe UI", 8);
              
                    lblChamado.TextAlign = ContentAlignment.MiddleLeft;
                    lblChamado.AutoSize = true;

                    //adm
                    lblUsuario.Text = chat.usuario;
                    lblUsuario.Size = new Size(800, 100);
                    lblUsuario.Visible = true;
                    lblUsuario.MaximumSize = new Size(5000, 3000); // largura máxima
                   
                    lblUsuario.BackColor = Color.Transparent;
                    lblUsuario.ForeColor = Color.White;
                    lblUsuario.Font = new Font("Segoe UI", 8);
                    lblUsuario.TextAlign = ContentAlignment.MiddleLeft;
                    lblUsuario.AutoSize = true;



                    lblAdm.Text = chat.adm;
                    lblAdm.Size = new Size(800, 100);
                    lblAdm.Visible = true;
                    lblAdm.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblAdm.Padding = new Padding(10);
                    lblAdm.BackColor = Color.Transparent;
                    lblAdm.ForeColor = Color.White;
                    lblAdm.Font = new Font("Segoe UI", 8);
                    lblAdm.TextAlign = ContentAlignment.MiddleLeft;
                    lblAdm.AutoSize = true;

                    // Cria um painel para alinhar a mensagem
                    Panel pnlMessage = new Panel();
                    pnlMessage.Width = 1600; //flpChat.Width + PnOpçõesChat.Width;// + 420;  // espaço total disponível
                    pnlMessage.Padding = new Padding(5);
                    pnlMessage.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
                    pnlMessage.BackColor = Color.FromArgb(30, 30, 30);
                    pnlMessage.Height = 60;





                    Panel pnlimagemUsuario = new Panel();
                    pnlimagemUsuario.Padding = new Padding(5);
                    pnlimagemUsuario.MaximumSize = new Size(30, 30);
                    if (string.IsNullOrWhiteSpace(imagemUsuario(chat.usuario)))
                    {
                        pnlimagemUsuario.BackgroundImage = Image.FromFile("E:\\user.png");
                    }
                    else if (System.IO.File.Exists(imagemUsuario(chat.usuario)))
                    {
                        pnlimagemUsuario.BackgroundImage = Image.FromFile(imagemUsuario(chat.usuario));
                    }

                    else

                    {
                        // Caso o arquivo não exista, usa imagem padrão
                        pnlimagemUsuario.BackgroundImage = Image.FromFile("E:\\user.png");
                    }
                    pnlimagemUsuario.BackgroundImageLayout = ImageLayout.Stretch;
                    pnlimagemUsuario.Tag = chat.Id;


                    // Adiciona o Label ao painel

                    pnlMessage.Controls.Add(lblUsuario);
                    pnlMessage.Controls.Add(UltimaMensagem);
                    pnlMessage.Controls.Add(lblChamado);
                    pnlMessage.Controls.Add(pnlimagemUsuario);


                    lblAdm.Left = 300;
                    lblAdm.Top = 0;

                    lblId.Left = 300;
                    lblId.Top = 0;

                    lblTitulo.Left = 300;
                    lblTitulo.Top = 0;


                    lblTitulo.Left = 300;
                    lblTitulo.Top = 0;

                    lblChamado.Left = pnlMessage.Width - (lblChamado.Width + 20);
                    lblChamado.Top = 5;

                    lblUsuario.Left = pnlimagemUsuario.Location.X + pnlimagemUsuario.Width + 20;
                    lblUsuario.Top = 15;

                    pnlimagemUsuario.Left = 10;
                    pnlimagemUsuario.Top = 15;



                    UltimaMensagem.Left = pnlimagemUsuario.Location.X + pnlimagemUsuario.Width + 10;
                    UltimaMensagem.Top = 30;

                    flpChatADM.Controls.Add(pnlMessage);

                    pnlMessage.MouseEnter += new EventHandler(PnlMessage_MouseEnter);
                    pnlMessage.MouseLeave += new EventHandler(PnlMessage_MouseLeave);

                    foreach (Control ctrl in pnlMessage.Controls)
                    {
                        ctrl.MouseEnter += new EventHandler(PnlMessage_MouseEnter);
                        ctrl.MouseLeave += new EventHandler(PnlMessage_MouseLeave);
                    }
                }
                leitor.Close();
            }
        }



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


        public string imagemUsuario(string email)
        {
            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
            string query = "SELECT FotoPerfil FROM Logigg WHERE Email = @Email";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (SqlDataReader leitor = cmd.ExecuteReader())
                    {
                        if (leitor.Read())
                        {
                            // Supondo que FotoPerfil seja uma string (URL ou Base64)
                            return leitor["FotoPerfil"].ToString();
                        }
                        else
                        {
                            return null; // Ou uma mensagem indicando que não encontrou
                        }
                    }
                }
            }
        }


    }
}
