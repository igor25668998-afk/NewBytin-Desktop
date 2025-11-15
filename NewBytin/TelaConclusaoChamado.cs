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
using static NewBytin.TelaDeLogin;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NewBytin
{
    public partial class TelaConclusaoChamado : Form
    {

        private int _idChamado;
        private string _emailUsuario;
        private TelaAdmInicial _telaPrincipal; // referência para atualizar

        public TelaConclusaoChamado(int idChamado, string emailUsuario, TelaAdmInicial telaPrincip)
        {
            InitializeComponent();
            _idChamado = idChamado;
            _emailUsuario = emailUsuario;
            _telaPrincipal = telaPrincip;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


        }


        

        private void TelaConclusaoChamado_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            ConcluirChamados("Concluído", _idChamado, DateTime.Today, textBox2.Text, comboBox1.Text, textBox1.Text);
            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.SqlLogado(dados.email, dados.senha);
            
            _telaPrincipal.RetornoChamados(Busca.emailRetornado);

           
            MessageBox.Show("Chamado concluído com sucesso!");

            this.Close();



        }

        public void ConcluirChamados(string status, int tag, DateTime DataFechamento, string solução, string tempo, string Observações)
        {
            string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
            string query = "UPDATE Chamados SET Status = @Status, DataFechamento = @DataFechamento,SolucaoAplicada = @SolucaoAplicada,TempoResolucao = @TempoResolucao,Observacoes = @Observacoes, VisualizaçãoNotificação = 0  WHERE IdChamado = @ID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();


                TelaDeChamados nn = new TelaDeChamados();

                using (SqlCommand cmd = new SqlCommand(query, conn))


                {
                    cmd.Parameters.AddWithValue("ID", tag);
                    cmd.Parameters.AddWithValue("@STATUS", status);
                    cmd.Parameters.AddWithValue("@SolucaoAplicada", solução);
                    cmd.Parameters.AddWithValue("@TempoResolucao", tempo);
                    cmd.Parameters.AddWithValue("@Observacoes", Observações);
                    cmd.Parameters.AddWithValue("@DataFechamento", DataFechamento);


                    cmd.ExecuteScalar();

                }

            }
        }
    }
}
