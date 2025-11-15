using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using static NewBytin.TelaDeChamados;

namespace NewBytin
{
    public partial class PopUpDeletarChamado : Form
    {
        private int _idChamado;
        private string _emailUsuario;
        private TelaDeChamados _telaPrincipal; // referência para atualizar

        public PopUpDeletarChamado(int idChamado, string emailUsuario, TelaDeChamados telaPrincipal)
        {
            InitializeComponent();
            _idChamado = idChamado;
            _emailUsuario = emailUsuario;
            _telaPrincipal = telaPrincipal;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = !string.IsNullOrEmpty(textBox1.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AtualizarChamado();
        }

        private void AtualizarChamado()
        {
            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
            string query = "UPDATE Chamados SET Status = @Status, Cancelamento = @Cancelamento WHERE IdChamado = @ID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", _idChamado);
                        cmd.Parameters.AddWithValue("@Status", "Cancelado");
                        cmd.Parameters.AddWithValue("@Cancelamento", textBox1.Text);

                        int linhasAfetadas = cmd.ExecuteNonQuery();

                        if (linhasAfetadas > 0)
                        {
                            MessageBox.Show("Chamado cancelado com sucesso!");

                            // Atualiza a tela principal filtrando pelo email
                            _telaPrincipal.AtualizarChamados(_emailUsuario);
                            _telaPrincipal.label3.Text = (String)_telaPrincipal.ContarNovosChamados().ToString();

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Nenhum chamado encontrado com esse ID.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar chamado: " + ex.Message);
            }
        }

        private void PopUpDeletarChamado_Load(object sender, EventArgs e)
        {

        }
    }
}
