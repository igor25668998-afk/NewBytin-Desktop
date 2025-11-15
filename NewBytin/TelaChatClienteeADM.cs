using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static NewBytin.TelaDeLogin;

namespace NewBytin
{
    public partial class TelaChatClienteeADM : Form
    {
        public TelaChatClienteeADM()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.SqlLogado(dados.email, dados.senha);
            label1.Text = Busca.nomeRetornado;
            label2.Text = Busca.emailRetornado;

            TelaDeChamados ContarNovosChamado = new TelaDeChamados();

            if (ContarNovosChamado.ContarNovosChamados() > 0)
            {
                label5.Text = ContarNovosChamado.ContarNovosChamados().ToString();
            }
            else { label5.Visible = false; }

            if (Busca.FotoPerfil == null) { } else { panel5.BackgroundImage = Image.FromFile(Busca.FotoPerfil); }




        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BtChamadasOpções_Click(object sender, EventArgs e)
        {
            this.Close();
            TelaDeGerenciarPerfis gerenciar = new TelaDeGerenciarPerfis();
            gerenciar.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
          

    }
}
}
