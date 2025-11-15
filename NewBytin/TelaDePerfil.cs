using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static NewBytin.TelaChat;
using static NewBytin.TelaDeChamados;
using static NewBytin.TelaDeLogin;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NewBytin
{
    public partial class TelaDePerfil : Form
    {
        public TelaDePerfil()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Atualiza contador de chamados
            TelaDeChamados contarNovosChamado = new TelaDeChamados();
            if (contarNovosChamado.ContarNovosChamados() > 0)
            {
                label3.Text = contarNovosChamado.ContarNovosChamados().ToString();
            }
            else { label3.Visible = false; }

            // Busca informações do usuário logado
            Sql busca = new Sql(dados.email, dados.senha);
            busca.AtualizarLogado(1);
            busca.SqlLogado(dados.email, dados.senha);
            label1.Text = busca.nomeRetornado;
            label2.Text = busca.emailRetornado;

            if (busca.FotoPerfil == null)
            {
            }
            else
            {
                panel5.BackgroundImage = Image.FromFile(busca.FotoPerfil);
            }

            if (busca.FotoPerfil != null)
            {
                pictureBox1.BackgroundImage = Image.FromFile(busca.FotoPerfil);
                pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            }

            string emailLogado = busca.emailRetornado;

            // Instância da classe de busca
            BuscaDadosUsuarios dadosUsuario = new BuscaDadosUsuarios();
            if (dadosUsuario.BuscarPorEmail(emailLogado))
            {
                label5.Text = dadosUsuario.Nome;
                // label6.Text = dadosUsuario.Email;
                // label8.Text = dadosUsuario.Telefone;
                label7.Text = dadosUsuario.Acesso;
            }
            else
            {
                MessageBox.Show("Usuário não encontrado.");
            }

            ContaTotais novaconta = new ContaTotais();
            novaconta.ContarChamados();
            label15.Text = novaconta.ChamadosRealizados.ToString();
            label16.Text = novaconta.ChamadosPendentes.ToString();
            label17.Text = novaconta.ChamadosConcluidos.ToString();

            if (busca.FotoPerfil == null)
            {
            }
            else
            {
                panel5.BackgroundImage = Image.FromFile(busca.FotoPerfil);
            }

            DadosIniciasAlteração(busca.emailRetornado,busca.senhaRetornada,busca.telefoneRetornado);  
        
        }

        private void TelaDePerfil_Load(object sender, EventArgs e)
        {
        
        }

        private void BtMensagensOpções_MouseLeave(object sender, EventArgs e)
        {
        }

        private void BtChamadasOpções_MouseLeave(object sender, EventArgs e)
        {
        }

        private void BtNotificaçõesOpções_MouseLeave(object sender, EventArgs e)
        {
        }

        private void BtPerfilOpções_MouseLeave(object sender, EventArgs e)
        {
        }

        private void BtPerfilOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtChamadasOpções.ForeColor = Color.DimGray;
            BtNotificaçõesOpções.ForeColor = Color.DimGray;
            BtPerfilOpções.ForeColor = Color.White;
            panel3.Location = new Point(panel3.Location.X, 209);
        }

        private void BtChamadasOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtChamadasOpções.ForeColor = Color.White;
            BtNotificaçõesOpções.ForeColor = Color.DimGray;
            BtPerfilOpções.ForeColor = Color.DimGray;
            panel3.Location = new Point(panel3.Location.X, 124);
        }

        private void BtMensagensOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.White;
            BtChamadasOpções.ForeColor = Color.DimGray;
            BtNotificaçõesOpções.ForeColor = Color.DimGray;
            BtPerfilOpções.ForeColor = Color.DimGray;
            panel3.Location = new Point(panel3.Location.X, 82);
        }

        private void BtNotificaçõesOpções_MouseEnter(object sender, EventArgs e)
        {
            BtMensagensOpções.ForeColor = Color.DimGray;
            BtChamadasOpções.ForeColor = Color.DimGray;
            BtNotificaçõesOpções.ForeColor = Color.White;
            BtPerfilOpções.ForeColor = Color.DimGray;
            panel3.Location = new Point(panel3.Location.X, 168);
        }

        private void BtMensagensOpções_Click(object sender, EventArgs e)
        {
            this.Hide();
            TelaChat novaTelaChat = Application.OpenForms["TelaChat"] as TelaChat;
            if (novaTelaChat == null)
                novaTelaChat = new TelaChat();
            novaTelaChat.Show();
        }

        private void BtChamadasOpções_Click(object sender, EventArgs e)
        {
            this.Hide();
            TelaDeChamados novaTelaChamados = new TelaDeChamados();
            novaTelaChamados.Show();
        }

        private void BtPerfilOpções_Click(object sender, EventArgs e)
        {
        }

        private void label9_Click(object sender, EventArgs e)
        {
        }

        private void BtOpçõesSair_Click(object sender, EventArgs e)
        {
            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.AtualizarLogado(0);
            Busca.AtualizarLogado(0);
            this.Close();
            TelaDeLogin novaTelaLogin = new TelaDeLogin();
            novaTelaLogin.Show();
        }

        public class BuscaDadosUsuarios
        {
            public string Nome { get; set; }
            public string Email { get; set; }
            public string Telefone { get; set; }
            public string Senha { get; set; }
            public string Logado { get; set; }
            public string Acesso { get; set; }

            public bool BuscarPorEmail(string email)
            {
                string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
                string query = "SELECT * FROM Logigg WHERE Email = @Email";

                using (SqlConnection conexao = new SqlConnection(connectionString))
                {
                    conexao.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conexao))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        SqlDataReader leitor = cmd.ExecuteReader();
                        if (leitor.Read())
                        {
                            Nome = leitor["Nome"].ToString();
                            Email = leitor["Email"].ToString();
                            Telefone = leitor["Telefone"].ToString();
                            Senha = leitor["Senha"].ToString();
                            Logado = leitor["Logado"].ToString();
                            Acesso = leitor["Acesso"].ToString();
                            return true;
                        }
                    }
                }
                return false;
            }
        }

        class ContaTotais
        {
            public int ChamadosRealizados;
            public int ChamadosPendentes;
            public int ChamadosConcluidos;

            public void ContarChamados()
            {
                string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
                string query = "SELECT COUNT(*) FROM Chamados WHERE EmailSolicitante = @Email";
                string query1 = "SELECT COUNT(*) FROM Chamados WHERE EmailSolicitante = @Email AND STATUS <> 'Concluido'";
                string query2 = "SELECT COUNT(*) FROM Chamados WHERE EmailSolicitante = @Email AND STATUS = 'Concluido'";
                Sql Busca = new Sql(dados.email, dados.senha);
                Busca.AtualizarLogado(1);
                Busca.SqlLogado(dados.email, dados.senha);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", Busca.emailRetornado);
                        ChamadosRealizados = (int)cmd.ExecuteScalar();
                    }
                    using (SqlCommand cmd = new SqlCommand(query1, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", Busca.emailRetornado);
                        ChamadosPendentes = (int)cmd.ExecuteScalar();
                    }
                    using (SqlCommand cmd = new SqlCommand(query2, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", Busca.emailRetornado);
                        ChamadosConcluidos = (int)cmd.ExecuteScalar();
                    }
                }
            }
        }

        private void label14_Click(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
        private void label15_Click(object sender, EventArgs e) { }
        private void label16_Click(object sender, EventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void label17_Click(object sender, EventArgs e) { }

        private void panel9_Paint(object sender, PaintEventArgs e) { }

        private void panel9_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string caminhoOriginal = openFileDialog.FileName;
                string pastaDestino = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ImagensSalvas");
                Directory.CreateDirectory(pastaDestino);
                string nomeArquivo = Path.GetFileName(caminhoOriginal);
                string caminhoDestino = Path.Combine(pastaDestino, nomeArquivo);

                if (pictureBox1.BackgroundImage != null)
                {
                    pictureBox1.BackgroundImage.Dispose();
                    pictureBox1.BackgroundImage = null;
                }
                if (File.Exists(caminhoDestino))
                {
                    File.Delete(caminhoDestino);
                }

                using (Image img = Image.FromFile(caminhoOriginal))
                {
                    img.Save(caminhoDestino);
                }

                MessageBox.Show("Imagem salva em: " + caminhoDestino);
                pictureBox1.BackgroundImage = Image.FromFile(caminhoDestino);
                pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;

                Sql busca = new Sql(dados.email, dados.senha);
                busca.AtualizarLogado(1);
                busca.SqlLogado(dados.email, dados.senha);
                adicionarFoto Novafoto = new adicionarFoto();
                Novafoto.conexãoBanco(busca.emailRetornado, caminhoDestino);
            }
        }

        class adicionarFoto
        {
            public void conexãoBanco(string Email, string Caminho)
            {
                string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
                string query = "UPDATE Logigg SET FotoPerfil = @Caminho WHERE Email = @Email";
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Email", Email);
                            cmd.Parameters.AddWithValue("@Caminho", Caminho);
                            int linhasAfetadas = cmd.ExecuteNonQuery();
                            if (linhasAfetadas > 0)
                            {
                                MessageBox.Show("Foto alterada com sucesso!");
                            }
                            else
                            {
                                MessageBox.Show("Nenhum Usuário encontrado com esse ID.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar chamado: " + ex.Message);
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void panel1_Click(object sender, EventArgs e)
        {
           
        }

        private void label8_Click(object sender, EventArgs e) { }
        private void panel6_Paint(object sender, PaintEventArgs e) { }

        private void panel6_Click(object sender, EventArgs e)
        {
           
        }

        private void panel7_Paint(object sender, PaintEventArgs e) { }

        private void panel7_Click(object sender, EventArgs e)
        {
           
        }
        private void TogglePanel(Panel panelClicado, List<Panel> todosOsPaineis)
        {
            const int painelExpandidoAltura = 120; // altura quando expandido
            const int painelNormalAltura = 31;   // altura padrão
            const int espacamento = 5;    // espaço entre painéis

            // 1) Encolhe todos, exceto o painel clicado
            foreach (var p in todosOsPaineis)
            {
                if (p != panelClicado)
                    p.Height = painelNormalAltura;
            }

            // 2) Garante que o painel clicado fique expandido
            panelClicado.Height = painelExpandidoAltura;

            // 3) Reorganiza as posições
            int y = todosOsPaineis[0].Location.Y;
            foreach (var p in todosOsPaineis)
            {
                p.Location = new Point(p.Location.X, y);
                y += p.Height + espacamento;
            }
        }

        private void DimPanel(List<Panel> todosOsPaineis)
        {

            int painelNormalAltura = 31;     // altura padrão
            int espacamento = 5;             // espaço entre painéis


            // 1️⃣ Todos os painéis voltam ao tamanho original
            foreach (var p in todosOsPaineis)
            {
                p.Height = painelNormalAltura;
            }

            // 2️⃣ Só o painel clicado será expandido (se for o caso)
           

            // 3️⃣ Reorganiza as posições dos painéis na ordem correta
            int y = todosOsPaineis[0].Location.Y;
            foreach (var p in todosOsPaineis)
            {
                p.Location = new Point(p.Location.X, y);
                y += p.Height + espacamento;
            }
        }


        private void panel8_Click(object sender, EventArgs e)
        {
           
        }

        private void panel8_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void panel7_MouseEnter(object sender, EventArgs e)
        {

        }

        private void panel6_MouseEnter(object sender, EventArgs e)
        {

            
        }

        private void panel1_MouseEnter(object sender, EventArgs e)
        {
            TogglePanel(panel1, new List<Panel> { panel1});

            foreach (Control ctrl in panel1.Controls)
            {
                ctrl.Visible = true;
            }

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }
        public void DadosIniciasAlteração(string email, string senha, string telefone)

        {
            TbEmailAlterar.Text = email;
            TbSenhaAlterar.Text = senha;
            TbConfirmarSenhaAlterar.Text = senha;
            TbTelefoneAlterar.Text = (string)telefone;



        }




        private void BtCadastrar_Click(object sender, EventArgs e)
        {
            Sql busca = new Sql(dados.email, dados.senha);
            busca.AtualizarLogado(1);
            Usuario AlterarUser  = new Usuario(TbEmailAlterar.Text, TbSenhaAlterar.Text, TbTelefoneAlterar.Text,busca.idRetornado);
            AlterarUser.SqlConectmetAlterar();



        }
        public class Usuario
        {
           
            public string email;
            public string telefone;
            public string senha;
            public int id;


            public Usuario( string email, string senha, string telefone,int id)
            {

           
                this.email = email;
                this.telefone = telefone;
                this.senha = senha;
                this.id = id;   
               




            }

           



            public void SqlConectmetAlterar()
            {

                string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
                string query = "UPDATE dbo.Logigg SET Email = @Email, Telefone = @Telefone, Senha = @Senha WHERE Id = @ID";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                     
                            cmd.Parameters.AddWithValue("@Email", email);
                            cmd.Parameters.AddWithValue("@Telefone", telefone);
                            cmd.Parameters.AddWithValue("@Senha", senha);
                            cmd.Parameters.AddWithValue("@ID", id);


                            int rowsAffected = cmd.ExecuteNonQuery();
                            MessageBox.Show("Seus Dados foram alterados com sucesso!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    

                    MessageBox.Show("Erro ao inserir dados: " + ex.Message);
                }



            }



        }

        private void panel1_MouseLeave(object sender, EventArgs e)
        {

            //panel1.Height = 31;

        }

        private void panel7_MouseEnter_1(object sender, EventArgs e)
        {

            panel1.Height = 31;
            foreach (Control ctrl in panel1.Controls)
            {
                ctrl.Visible = (ctrl == label8);
            }
        }

        private void BtNotificaçõesOpções_Click(object sender, EventArgs e)
        {
            this.Close();
            TelaDeNotificações novaTelaNotificações = new TelaDeNotificações();
            novaTelaNotificações.Show();
        }

        private void TelaDePerfil_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
               
                Sql Busca = new Sql(dados.email, dados.senha);

                Busca.AtualizarLogado(0);

            }
        }
    }
}
