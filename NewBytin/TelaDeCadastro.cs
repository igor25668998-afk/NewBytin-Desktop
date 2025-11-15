using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static NewBytin.TelaDeCadastro.Compartilhado;
using static NewBytin.TelaDeCadastro.Usuario;

namespace NewBytin
{
    public partial class TelaDeCadastro : Form
    {
        public TelaDeCadastro()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            panel2.Left = (this.ClientSize.Width - panel2.Width) / 2;
            panel1.Dock = DockStyle.Fill;
        }

        private void TbNomeCadastro_MouseLeave(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true; }

            if (TtSenhaCadatro.Text != TbConfirmarSenhaCadastro.Text)
            {

                LbSenhaDiferenteCadastro.Visible = true;
                BtCadastrar.Enabled = false;

            }
            else if (TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = false;
            }
            else
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = true;
            }




        }

        private void BtCriarContaLogin_Click(object sender, EventArgs e)
        {

            Usuarios.Add(new Usuario(TbNomeCadastro.Text, TbEmailCadastro.Text, TbTelefone.Text, TtSenhaCadatro.Text));

            MessageBox.Show("Usuário Cadastrado!");

            Application.Run(new TelaDeLogin());



        }


        private void TtSenhaCadatro_TextChanged(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true; }

            if (TtSenhaCadatro.Text != TbConfirmarSenhaCadastro.Text)
            {

                LbSenhaDiferenteCadastro.Visible = true;
                BtCadastrar.Enabled = false;

            }
            else
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = true;
            }
        }

        private void TbEmailCadastro_MouseLeave(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true; }

            if (TtSenhaCadatro.Text != TbConfirmarSenhaCadastro.Text)
            {

                LbSenhaDiferenteCadastro.Visible = true;
                BtCadastrar.Enabled = false;

            }
            else if (TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = false;
            }
            else
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = true;
            }

        }

        private void TbTelefone_MouseLeave(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true; }

            if (TtSenhaCadatro.Text != TbConfirmarSenhaCadastro.Text)
            {

                LbSenhaDiferenteCadastro.Visible = true;
                BtCadastrar.Enabled = false;

            }
            else if (TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = false;
            }
            else
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = true;
            }
        }

        private void TtSenhaCadatro_MouseLeave(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true; }

            if (TtSenhaCadatro.Text != TbConfirmarSenhaCadastro.Text)
            {

                LbSenhaDiferenteCadastro.Visible = true;
                BtCadastrar.Enabled = false;

            }
            else if (TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = false;
            }
            else
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = true;
            }

        }

        private void TbConfirmarSenhaCadastro_MouseLeave(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true; }

            if (TtSenhaCadatro.Text != TbConfirmarSenhaCadastro.Text)
            {

                LbSenhaDiferenteCadastro.Visible = true;
                BtCadastrar.Enabled = false;

            }
            else if (TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = false;
            }
            else
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = true;
            }

        }

        private void TbNomeCadastro_MouseEnter(object sender, EventArgs e)
        {

        }

        private void TbNomeCadastro_Enter(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true;
                

            }
        }



        public class Compartilhado
        {
            public static List<Usuario> Usuarios = new List<Usuario>();


        }

        public class Usuario
        {
            public String nome;
            public String email;
            public String telefone;
            public String senha;
            public bool Logado;


            public Usuario(String nome, String email, String telefone, String senha)
            {

                this.nome = nome;
                this.email = email;
                this.telefone = telefone;
                this.senha = senha;
                Logado = false;




            }





            public void SqlConectmet() {

                string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
                string query = "INSERT INTO dbo.Logigg (Nome, Email, Telefone, Senha, Logado,Acesso) VALUES (@Nome, @Email, @Telefone, @Senha, '0','Usuário')";

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Nome", nome);
                            cmd.Parameters.AddWithValue("@Email", email);
                            cmd.Parameters.AddWithValue("@Telefone", telefone);
                            cmd.Parameters.AddWithValue("@Senha", senha);


                            int rowsAffected = cmd.ExecuteNonQuery();
                            Console.WriteLine($"{rowsAffected} registro(s) inserido(s) com sucesso!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erro ao inserir dados: " + ex.Message);
                }



            }



        }

    
        
        private void button1_Click(object sender, EventArgs e)
        {
           

        }

        private void TbNomeCadastro_TextChanged(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true; }

            if (TtSenhaCadatro.Text != TbConfirmarSenhaCadastro.Text)
            {

                LbSenhaDiferenteCadastro.Visible = true;
                BtCadastrar.Enabled = false;

            }
            else if (TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = false;
            }
            else
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = true;
            }
        }

        private void TbConfirmarSenhaCadastro_TextChanged(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true; }

            if (TtSenhaCadatro.Text != TbConfirmarSenhaCadastro.Text)
            {

                LbSenhaDiferenteCadastro.Visible = true;
                BtCadastrar.Enabled = false;

            }
            else if (TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = false;
            }
            else
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = true;
            }
        }

        private void BtCriarContaLogin_Click_1(object sender, EventArgs e)
        {


            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;
                MessageBox.Show("Preencha os campos em branco!");

            }
            else { BtCadastrar.Enabled = true;

                Usuario novouser = new Usuario(TbNomeCadastro.Text, TbEmailCadastro.Text, TbTelefone.Text, TtSenhaCadatro.Text);

                novouser.SqlConectmet();



                TbNomeCadastro.Clear();
                TbEmailCadastro.Clear();
                TbTelefone.Clear();
                TtSenhaCadatro.Clear();
                TbConfirmarSenhaCadastro.Clear();
                MessageBox.Show("Usuário cadastrado!");


                this.Hide();
                TelaDeLogin Novatela = new TelaDeLogin();
                Novatela.Show();
                this.Close();
            }



        }

        private void TbConfirmarSenhaCadastro_MouseEnter(object sender, EventArgs e)
        {
           

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            TelaDeLogin Novatela = new TelaDeLogin();
            Novatela.Show();
        }

        private void TbEmailCadastro_TextChanged(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true; }

            if (TtSenhaCadatro.Text != TbConfirmarSenhaCadastro.Text)
            {

                LbSenhaDiferenteCadastro.Visible = true;
                BtCadastrar.Enabled = false;

            }
            else if (TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = false;
            }
            else
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = true;
            }
        }

        private void TbTelefone_TextChanged(object sender, EventArgs e)
        {
            if (TbNomeCadastro.Text == string.Empty || TbEmailCadastro.Text == string.Empty || TbTelefone.Text == string.Empty || TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {

                BtCadastrar.Enabled = false;

            }
            else { BtCadastrar.Enabled = true; }

            if (TtSenhaCadatro.Text != TbConfirmarSenhaCadastro.Text)
            {

                LbSenhaDiferenteCadastro.Visible = true;
                BtCadastrar.Enabled = false;

            }
            else if (TtSenhaCadatro.Text == string.Empty || TbConfirmarSenhaCadastro.Text == string.Empty)
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = false;
            }
            else
            {
                LbSenhaDiferenteCadastro.Visible = false;
                BtCadastrar.Enabled = true;
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TelaDeCadastro_Load(object sender, EventArgs e)
        {

        }

        private void TtSenhaCadatro_MouseEnter(object sender, EventArgs e)
        {
     
        }
    }
        
        
        
    }

