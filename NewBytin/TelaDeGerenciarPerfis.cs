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
    public partial class TelaDeGerenciarPerfis : Form
    {
        private string emailUsuarioAtual;


        public TelaDeGerenciarPerfis()
        {


            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.SqlLogado(dados.email, dados.senha);
            label1.Text = Busca.nomeRetornado;
            label2.Text = Busca.emailRetornado;
            RetornoChamados(Busca.emailRetornado);

            TelaAdmInicial novo = new TelaAdmInicial();
            label5.Text = (String)novo.ContarNovosChamadosADM().ToString();

            if (novo.ContarNovosChamadosADM() > 0)
            {
                label5.Text = novo.ContarNovosChamadosADM().ToString();
            }
            else { label5.Visible = false; }


        }

        private void BtMensagensOpções_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void BtMensagensOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.White;
            BtChamadasOpções.ForeColor = Color.DimGray;
            BtNotificaçõesOpções.ForeColor = Color.DimGray;

            panel3.Location = new Point(panel3.Location.X, 82);
        }

        private void BtChamadasOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtChamadasOpções.ForeColor = Color.White;
            BtNotificaçõesOpções.ForeColor = Color.DimGray;

            panel3.Location = new Point(panel3.Location.X, 120);
        }

        private void BtNotificaçõesOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtChamadasOpções.ForeColor = Color.DimGray;
            BtNotificaçõesOpções.ForeColor = Color.White;

            panel3.Location = new Point(panel3.Location.X, 168);
        }

        private void BtMensagensOpções_Click(object sender, EventArgs e)
        {
            this.Close();
           TelaAdmInicial adm = new TelaAdmInicial();
            adm.Show();
        }

        private void TelaDeGerenciarPerfis_Load(object sender, EventArgs e)
        {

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

        public class Chamado
        {
            public int Id { get; set; } 
            public string Nome { get; set; }
            public string Email { get; set; }
            public string Telefone { get; set; }
            public string Senha { get; set; }
            public string Logado { get; set; }
            public string Acesso { get; set; }
            public string FotoPerfil { get; set; }

            

        }
        private void AddMessage(int conta, bool isUser)
        {
        }
        public void AtualizarChamados(string emailUsuario)
        {
            flpChatADMUsuarios.Controls.Clear();  // limpa os painéis existentes
            RetornoChamados(emailUsuario); // recria os painéis do usuário específico
        }


        public void RetornoChamados(string emailUsuario)
        {
            this.emailUsuarioAtual = emailUsuario;
  

            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";

            using (SqlConnection conexao = new SqlConnection(connectionString))
            {
                conexao.Open();

                string query = "SELECT * FROM Logigg";

                SqlCommand cmd = new SqlCommand(query, conexao);
                
                SqlDataReader leitor = cmd.ExecuteReader();

                // Limpa o painel de chamados
                flpChatADMUsuarios.Controls.Clear();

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
                    flpChatADMUsuarios.Controls.Add(lblVazio);
                    return; // sai do método sem tentar ler
                }

                // Se houver registros, percorre normalmente
                while (leitor.Read())
                {
                    Chamado chamado = new Chamado()
                    {
                        Id = Convert.ToInt32(leitor["Id"]),
                        Nome = leitor["Nome"].ToString(),
                        Email = leitor["Email"].ToString(),
                        Telefone = leitor["Telefone"].ToString(),
                        Senha = leitor["Senha"].ToString(),
                        Logado = leitor["Logado"].ToString(),
                        Acesso = leitor["Acesso"].ToString(),
                        FotoPerfil = leitor["FotoPerfil"].ToString(),



                    };

                    //for (int i = 1; i <= conta; i++) {
             


                    // Cria o Label da mensagem
                    Label lblNome = new Label();
                    Label lblEmail = new Label();
                    Label lblTelefone = new Label();
                    Label lblSenha = new Label();
                    Label lbLLogado= new Label();
                    Label lblAcesso = new Label();
                    Label lblFotoPerfil = new Label();


                    //Nome
                    lblNome.Text = chamado.Nome;
                    lblNome.Size = new Size(800, 100);
                    lblNome.Visible = true;
                    lblNome.MaximumSize = new Size(5000, 3000); // largura máxima
              
                    lblNome.BackColor = Color.Transparent;
                    lblNome.ForeColor = Color.White;
                    lblNome.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                    lblNome.TextAlign = ContentAlignment.MiddleLeft;
                    lblNome.AutoSize = true;

                    //Email
                    lblEmail.Text = chamado.Email;
                    lblEmail.Size = new Size(800, 100);
                    lblEmail.Visible = true;
                    lblEmail.MaximumSize = new Size(5000, 3000); // largura máxima
       
                    lblEmail.BackColor = Color.Transparent;
                    lblEmail.ForeColor = Color.White;
                    lblEmail.Font = new Font("Segoe UI", 6);
                    lblEmail.TextAlign = ContentAlignment.MiddleLeft;
                    lblEmail.AutoSize = true;

                    //Telefone
                    lblTelefone.Text = chamado.Telefone;
                    lblTelefone.Size = new Size(800, 100);
                    lblTelefone.Visible = true;
                    lblTelefone.MaximumSize = new Size(5000, 3000); // largura máxima
                 
                    lblTelefone.BackColor = Color.Transparent;
                    lblTelefone.Font = new Font("Segoe UI", 15);
                    lblTelefone.TextAlign = ContentAlignment.MiddleLeft;
                    lblTelefone.AutoSize = true;

                    //Senha
                    lblSenha.Text = chamado.Senha;
                    lblSenha.Size = new Size(800, 100);
                    lblSenha.Visible = true;
                    lblSenha.MaximumSize = new Size(5000, 3000); // largura máxima
                    lblSenha.Padding = new Padding(10);
                    lblSenha.BackColor = Color.Transparent;
                    lblSenha.ForeColor = Color.White;
                    lblSenha.Font = new Font("Segoe UI", 8);
                    lblSenha.TextAlign = ContentAlignment.MiddleLeft;
                    lblSenha.AutoSize = true;

                    //Logado
                    lbLLogado.Text = chamado.Logado;
                    lbLLogado.Size = new Size(800, 100);
                    lbLLogado.Visible = true;
                    lbLLogado.MaximumSize = new Size(5000, 3000); // largura máxima
                   
                    lbLLogado.BackColor = Color.Transparent;
                    lbLLogado.ForeColor = Color.White;
                    lbLLogado.Font = new Font("Segoe UI", 8);
                    lbLLogado.TextAlign = ContentAlignment.MiddleLeft;
                    lbLLogado.AutoSize = true;

                    //Acesso
                    lblAcesso.Text = chamado.Acesso;
                    lblAcesso.Size = new Size(1000, 200);
                    lblAcesso.Visible = true;
                    lblAcesso.MaximumSize = new Size(5000, 3000); // largura máxima
     
                    lblAcesso.BackColor = Color.Transparent;
                    lblAcesso.ForeColor = Color.White;
                    lblAcesso.Font = new Font("Segoe UI", 6);
                    lblAcesso.TextAlign = ContentAlignment.MiddleLeft;
                    lblAcesso.AutoSize = true;

 
                  
                    // Cria um painel para alinhar a mensagem
                    Panel pnlMessage = new Panel();
                    pnlMessage.Width = 1600; //flpChat.Width + PnOpçõesChat.Width;// + 420;  // espaço total disponível
                    pnlMessage.Padding = new Padding(5);
                    pnlMessage.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
                    pnlMessage.BackColor = Color.FromArgb(30, 30, 30);
                    pnlMessage.Height = 60;
                

     


                    Panel pnlimageUsuario = new Panel();
                    pnlimageUsuario.Padding = new Padding(5);
                    pnlimageUsuario.MaximumSize = new Size(35, 35);

                    if (string.IsNullOrWhiteSpace(chamado.FotoPerfil))
                    {
                        pnlimageUsuario.BackgroundImage = Image.FromFile("E:\\user.png");
                    }
                    else if (System.IO.File.Exists(chamado.FotoPerfil))
                    {
                        pnlimageUsuario.BackgroundImage = Image.FromFile(chamado.FotoPerfil);
                    }
                    else
                    {
                        // Caso o arquivo não exista, usa imagem padrão
                        pnlimageUsuario.BackgroundImage = Image.FromFile("E:\\user.png");
                    }
                    pnlimageUsuario.BackgroundImageLayout = ImageLayout.Stretch;
                    pnlimageUsuario.Tag = chamado.Id;


                    Panel pnlimageRebaixarElevar = new Panel();
                    pnlimageRebaixarElevar.Padding = new Padding(5);
                    pnlimageRebaixarElevar.MaximumSize = new Size(15, 15);
                  

                    if (chamado.Acesso == "Administrador")
                    {
                        pnlimageRebaixarElevar.BackgroundImage = Image.FromFile("E:\\down.png");
                    }
                    else if (chamado.Acesso == "Usuário")
                    {
                        pnlimageRebaixarElevar.BackgroundImage = Image.FromFile("E:\\arrow (1).png");
                    }
                   
                    pnlimageRebaixarElevar.BackgroundImageLayout = ImageLayout.Stretch;
                    pnlimageUsuario.Tag = chamado.Id;



                    Panel pnlimageEditar = new Panel();
                    pnlimageEditar.Padding = new Padding(5);
                    pnlimageEditar.MaximumSize = new Size(15, 15);
                    pnlimageEditar.BackgroundImage = Image.FromFile("E:\\pencil (1).png");
                    pnlimageEditar.BackgroundImageLayout = ImageLayout.Stretch;
                    pnlimageUsuario.Tag = chamado.Id;


                    Panel pnlimageDeletar = new Panel();
                    pnlimageDeletar.Padding = new Padding(5);
                    pnlimageDeletar.MaximumSize = new Size(15, 15);
                    pnlimageDeletar.BackgroundImage = Image.FromFile("E:\\delete.png");
                    pnlimageDeletar.BackgroundImageLayout = ImageLayout.Stretch;
                    // pnlimageUsuario.Tag = chamado.tag;




                    // Adiciona o Label ao painel

                    pnlMessage.Controls.Add(lblNome);
                    pnlMessage.Controls.Add(lblEmail);
                    pnlMessage.Controls.Add(lblTelefone);
                    pnlMessage.Controls.Add(lblSenha);
                    pnlMessage.Controls.Add(lbLLogado);
                    pnlMessage.Controls.Add(lblAcesso);
                    pnlMessage.Controls.Add(pnlimageUsuario);
                    pnlMessage.Controls.Add(pnlimageRebaixarElevar);
                    pnlMessage.Controls.Add(pnlimageDeletar);
                    pnlMessage.Controls.Add(pnlimageEditar);
                    



                    lblNome.Left = pnlimageUsuario.Location.X + pnlimageUsuario.Width + 15;
                    lblNome.Top = 15;

                    lblEmail.Left = pnlimageUsuario.Location.X + pnlimageUsuario.Width + 18;
                    lblEmail.Top = 30;

                    lblTelefone.Left = 300;
                    lblTelefone.Top = 50;


                    lblSenha.Left = 100;
                    lblSenha.Top = 80;

                    lbLLogado.Left = 100;
                    lbLLogado.Top = 110;


                    lblAcesso.Left = pnlimageUsuario.Location.X + pnlimageUsuario.Width + 18;
                    lblAcesso.Top = 45;


                    pnlimageUsuario.Left = 10;
                    pnlimageUsuario.Top = 15;



                    pnlimageRebaixarElevar.Left = pnlMessage.Width - (pnlimageRebaixarElevar.Width + 50);
                    pnlimageRebaixarElevar.Top = 25;



                    pnlimageDeletar.Left = pnlMessage.Width - (pnlimageDeletar.Width + 20);
                    pnlimageDeletar.Top = 25;

                    pnlimageEditar.Left = pnlMessage.Width - (pnlimageEditar.Width + 80);
                    pnlimageEditar.Top = 25;

                    
                    // Adiciona o painel ao formulário


                    pnlMessage.MouseEnter += new EventHandler(PnlMessage_MouseEnter);
                    pnlMessage.MouseLeave += new EventHandler(PnlMessage_MouseLeave);

               




                    // Também adiciona aos controles internos (Label, etc.)
                    foreach (Control ctrl in pnlMessage.Controls)
                    {
                        ctrl.MouseEnter += new EventHandler(PnlMessage_MouseEnter);
                        ctrl.MouseLeave += new EventHandler(PnlMessage_MouseLeave);
                    }

               

                    // Adiciona o painel ao formulário
                    flpChatADMUsuarios.Controls.Add(pnlMessage);
                    flpChatADMUsuarios.ScrollControlIntoView(pnlMessage);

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

        private void BtNotificaçõesOpções_Click(object sender, EventArgs e)
        {
            this.Close();
            TelaChatComclienteAll gerenciar = new TelaChatComclienteAll();
            gerenciar.Show();
        }
    }
}
