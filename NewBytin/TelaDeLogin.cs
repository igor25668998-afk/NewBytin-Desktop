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
using static NewBytin.TelaDeCadastro;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace NewBytin
{
    public partial class TelaDeLogin : Form
    {

        public static class dados {
            public  static string email;
            public static string senha;
        }
        

        public static class Globais
        {
            public static Usuario Acesso;
        }

       
        public TelaDeLogin()
        {
            InitializeComponent();
         
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            panel3.Dock = DockStyle.Fill;
            panel1.Dock = DockStyle.Fill;



        }

        private void BotãoLogin_Click(object sender, EventArgs e)
        {
          

            if (TbEmailLogin.Text == string.Empty || TbSenhaLogin.Text == string.Empty)
            {

                LbCampoEmBrancoLogin.Visible = true;
                BotãoLogin.Enabled = false;

            }
            else
            {
               
                dados.email = TbEmailLogin.Text;
                dados.senha = TbSenhaLogin.Text;

                BtCriarContaLogin.Enabled = true;
                Sql BuscaLogin = new Sql(TbEmailLogin.Text, TbSenhaLogin.Text);
                

               

                if (BuscaLogin.SqlLogado(dados.email, dados.senha))
                    {

   
                    if (BuscaLogin.Acesso == "Usuário")
                    {
                        TelaChat Novatela = new TelaChat();
                        Novatela.Show();
                        

                    }
                    else if (BuscaLogin.Acesso == "Administrador")
                    {
                        TelaAdmInicial Novatela = new TelaAdmInicial();
                        Novatela.Show();

                    }

                    BuscaLogin.AtualizarLogado(1);

                    this.Hide();

                        TbEmailLogin.Clear();
                        TbSenhaLogin.Clear();



                    //Globais.Acesso = User;

                }
                    else { MessageBox.Show("Usuario ou Senha incorretos!"); }


                }


          

        }


        public class Sql
        {
            string email;
            string senha;
            public int idRetornado;
            public string nomeRetornado;
            public string emailRetornado;
            public string telefoneRetornado;
            public string senhaRetornada;
            public string FotoPerfil;
            public string Acesso;
            public string Logado;


            public Sql(string email, string senha)
            {
                this.email = email;
                this.senha = senha;

            }



            public bool SqlLogado(string email, string senha)
            {
                const string cs = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
                const string query = @"
        SELECT TOP (1) Id, Nome, Email, Telefone, Senha, Logado, Acesso, FotoPerfil
        FROM dbo.Logigg
        WHERE Email = @Email AND Senha = @Senha;";

                using (var conn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;
                    cmd.Parameters.Add("@Senha", SqlDbType.NVarChar, 256).Value = senha; // *Ideal*: senha hash

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        // leitura robusta (ver item 3)
                        int iId = reader.GetOrdinal("Id");
                        int iNome = reader.GetOrdinal("Nome");
                        int iEmail = reader.GetOrdinal("Email");
                        int iTelefone = reader.GetOrdinal("Telefone");
                        int iSenha = reader.GetOrdinal("Senha");
                        int iLogado = reader.GetOrdinal("Logado");
                        int iAcesso = reader.GetOrdinal("Acesso");
                        int iFotoPerfil = reader.GetOrdinal("FotoPerfil");

                        this.idRetornado = reader.GetInt32(iId);
                        this.nomeRetornado = reader.IsDBNull(iNome) ? null : reader.GetString(iNome);
                        this.emailRetornado = reader.IsDBNull(iEmail) ? null : reader.GetString(iEmail);
                        this.telefoneRetornado = reader.IsDBNull(iTelefone) ? null : reader.GetString(iTelefone);
                        this.senhaRetornada = reader.IsDBNull(iSenha) ? null : reader.GetString(iSenha);
                        this.Logado = reader.IsDBNull(iLogado) ? null : reader[iLogado].ToString();
                        this.Acesso = reader.IsDBNull(iAcesso) ? null : reader.GetString(iAcesso);
                        this.FotoPerfil = reader.IsDBNull(iFotoPerfil) ? null : reader.GetString(iFotoPerfil);

                        return true;
                    }
                }
            }

            public void AtualizarLogado(int logado)
            {
                const string cs = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
                const string query = "UPDATE dbo.Logigg SET Logado = @Logado WHERE Id = @ID;";

                using (var conn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = this.idRetornado;
                    cmd.Parameters.Add("@Logado", SqlDbType.Int).Value = logado;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }


        }

        private void BtCriarContaLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            TelaDeCadastro Novatela = new TelaDeCadastro();
            Novatela.Show();
            
        }

        private void TelaDeLogin_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            TbSenhaLogin.PasswordChar = '\0';
            button2.Visible = true;
            button1.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TbSenhaLogin.PasswordChar = '*';
            button1.Visible = true;
            button2.Visible = false;
        }

        private void TbEmailLogin_MouseHover(object sender, EventArgs e)
        {
            if (TbEmailLogin.Text != string.Empty && TbSenhaLogin.Text != string.Empty)
            {

                LbCampoEmBrancoLogin.Visible = false;
                BotãoLogin.Enabled = true;

            }
            else {
                LbCampoEmBrancoLogin.Visible = true;
                BotãoLogin.Enabled = false;
            }
        }

        private void TbSenhaLogin_MouseHover(object sender, EventArgs e)
        {
            if (TbEmailLogin.Text != string.Empty && TbSenhaLogin.Text != string.Empty)
            {

                LbCampoEmBrancoLogin.Visible = false;
                BotãoLogin.Enabled = true;

            }
            else
            {
                LbCampoEmBrancoLogin.Visible = true;
                BotãoLogin.Enabled = false;
            }
        }

        private void TbEmailLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void LbCampoEmBrancoLogin_Click(object sender, EventArgs e)
        {

        }

        private void TbSenhaLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void BtCriarContaLogin_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            TelaDeCadastro Novatela = new TelaDeCadastro();
            Novatela.Show();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TbSenhaLogin_MouseLeave(object sender, EventArgs e)
        {
            if (TbEmailLogin.Text != string.Empty && TbSenhaLogin.Text != string.Empty)
            {

                LbCampoEmBrancoLogin.Visible = false;
                BotãoLogin.Enabled = true;

            }
            else
            {
                LbCampoEmBrancoLogin.Visible = true;
                BotãoLogin.Enabled = false;
            }
        }

        private void TbEmailLogin_MouseLeave(object sender, EventArgs e)
        {
            if(TbEmailLogin.Text != string.Empty && TbSenhaLogin.Text != string.Empty)
            {

                LbCampoEmBrancoLogin.Visible = false;
                BotãoLogin.Enabled = true;

            }
            else
            {
                LbCampoEmBrancoLogin.Visible = true;
                BotãoLogin.Enabled = false;
            }
        }
    }
}
