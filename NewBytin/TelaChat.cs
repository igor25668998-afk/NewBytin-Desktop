using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static NewBytin.TelaDeLogin;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace NewBytin
{
    public partial class TelaChat : Form
    {
        public object Label3 { get; internal set; }
        static int etapa = 1;
        static string OpçãoSelecionada;
        static string problema;
        static string descricao;
      


        public TelaChat()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            panel1.Dock = DockStyle.Fill;

            PnChat.BackColor = Color.FromArgb(30, 30, 30);
            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.SqlLogado(dados.email, dados.senha);

            label1.Text = Busca.nomeRetornado;
            label2.Text = Busca.emailRetornado;

            TelaDeChamados ContarNovosChamado = new TelaDeChamados();
       
            if (ContarNovosChamado.ContarNovosChamados() > 0)
            {
                label3.Text = ContarNovosChamado.ContarNovosChamados().ToString();
            }
            else { label3.Visible = false; }

            if (Busca.FotoPerfil == null) { } else { panel5.BackgroundImage = Image.FromFile(Busca.FotoPerfil);  }
                

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BtOpçõesChat_Click(object sender, EventArgs e)
        {

            if (PnOpçõesChat.Width == 0)
            {

              

                PnOpçõesChat.Width = 266;

                BtOpçõesChat.Location = new Point(280, BtOpçõesChat.Location.Y);

                PnChat.Width = this.ClientSize.Width - PnOpçõesChat.Width - 170;
                //PnChat.Width = 1475;
                PnChat.Location = new Point(PnOpçõesChat.Width + 80, 70);
                PnChat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                TbMensagemChat.Location = new Point(PnOpçõesChat.Width + 120, TbMensagemChat.Location.Y);
                TbMensagemChat.Width = this.ClientSize.Width - PnOpçõesChat.Width - 280;
                button1.Location = new Point((TbMensagemChat.Location.X + TbMensagemChat.Width) - (button1.Width + 10), button1.Location.Y);
                Sql Busca = new Sql(dados.email, dados.senha);
                Busca.SqlLogado(dados.email, dados.senha);

                label1.Text = Busca.nomeRetornado;
                label2.Text = Busca.emailRetornado;
                flpChat.Width = PnChat.Width + 300;
                
                flpChat.Location = new Point(0, flpChat.Location.Y);
            }
            else {
                
                PnOpçõesChat.Width = 0;

                

                BtOpçõesChat.Location = new Point(0, BtOpçõesChat.Location.Y);
                //PnChat.Width = 1725;//1173

                PnChat.Width = this.ClientSize.Width - PnOpçõesChat.Width - 170;
                PnChat.Location = new Point(92, 70);
                PnChat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                TbMensagemChat.Width = this.ClientSize.Width - PnOpçõesChat.Width - 400;//1550
                TbMensagemChat.Location = new Point(182, TbMensagemChat.Location.Y);
                button1.Location = new Point((TbMensagemChat.Location.X + TbMensagemChat.Width) - (button1.Width + 10), button1.Location.Y);
                //button1.Location = new Point(1680, button1.Location.Y);

               
                flpChat.Width = PnChat.Width;
                flpChat.Location = new Point((this.ClientSize.Width - flpChat.Width) / 2, flpChat.Location.Y);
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

        private void BtChamadasOpções_Click(object sender, EventArgs e)
        {
            this.Hide();
            TelaDeChamados NovatelaChamados = new TelaDeChamados();
            NovatelaChamados.Show();
            
        }

        private void BtNotificaçõesOpções_Click(object sender, EventArgs e)
        {
            this.Hide();
            TelaDeNotificações novaTelaNotificações = new TelaDeNotificações();
            novaTelaNotificações.Show();
        }

        private void BtPerfilOpções_Click(object sender, EventArgs e)
        {
            this.Hide();
            TelaDePerfil Perfil = new TelaDePerfil();
            Perfil.Show();  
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

        private void BtMensagensOpções_Click(object sender, EventArgs e)

           
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            ChatBotTI chatBotTI = new ChatBotTI();


            AddMessage(TbMensagemChat.Text, true);

           
            AddMessage(chatBotTI.ObterResposta(TbMensagemChat.Text), false);
               
           

           

            


            TbMensagemChat.Clear();


        }

        private void AddMessage(string text, bool isUser)
        {
            // Cria o Label da mensagem
            Label lblMessage = new Label();
            lblMessage.Text = text; 
            lblMessage.Size = new Size(800, 100); 
            lblMessage.Visible = true;
            lblMessage.MaximumSize = new Size(5000, 3000); // largura máxima
            lblMessage.Padding = new Padding(10);
            lblMessage.BackColor = isUser ? Color.Gray : Color.Gray;
            lblMessage.ForeColor = Color.White;
            lblMessage.Font = new Font("Segoe UI", 8);
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            lblMessage.AutoSize = true;


            // Cria um painel para alinhar a mensagem
            Panel pnlMessage = new Panel();            
            pnlMessage.Width =1480; // espaço total disponível
            pnlMessage.Padding = new Padding(5);
            pnlMessage.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;

            pnlMessage.Height = lblMessage.Height + 80;

            Sql Busca = new Sql(dados.email, dados.senha);
            Busca.SqlLogado(dados.email, dados.senha);

            label1.Text = Busca.nomeRetornado;
            Panel pnlimage = new Panel();
            pnlimage.Padding = new Padding(5);
            pnlimage.MaximumSize = new Size(40, 40);
            //pnlimage.BackgroundImage = isUser ? Image.FromFile("C:\\Users\\4886224\\Downloads\\user.png") : Image.FromFile("C:\\Users\\4886224\\Downloads\\robot-assistant.png");
            //pnlimage.BackgroundImage = isUser ? Image.FromFile("C:\\Users\\igor2\\Downloads\\Picture1.png") : Image.FromFile("C:\\Users\\igor2\\Downloads\\Picture2.png");
            string imagemAlternativa = "E:\\user.png"; // informe aqui o caminho da imagem alternativa

            string imagemUsuario = !string.IsNullOrEmpty(Busca.FotoPerfil)
                ? Busca.FotoPerfil
                : imagemAlternativa;

            pnlimage.BackgroundImage = isUser
                ? Image.FromFile(imagemUsuario)
                : Image.FromFile("E:\\chat-bot-robot-avatar-in-circle-round-shape-isolated-on-white-background-stock-illustration-ai-technology-futuristic-helper-communication-conversation-concept-in-flat-style-vector-removebg-preview.png");
            pnlimage.BackgroundImageLayout = ImageLayout.Stretch;


            // Alinha à esquerda ou à direita

            lblMessage.Anchor = AnchorStyles.Top;
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;

            // Adiciona o Label ao painel
            pnlMessage.Controls.Add(pnlimage);
            pnlMessage.Controls.Add(lblMessage);

            // Define a posição horizontal
            lblMessage.Left = isUser ? pnlMessage.Width - lblMessage.Width - 80 : 80;
            pnlimage.Left = isUser ? pnlMessage.Width - pnlimage.Width - 20 : 20;



            flpChat.Controls.Add(pnlMessage);
            flpChat.ScrollControlIntoView(pnlMessage);
        }



        public class ChatBotTI
        {
 
           
          

            public ChatBotTI() 
            
            
            
            { }  

private Dictionary<string, string> respostas = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
  
{
    // SAUDAÇÕES Etapa 1
{ "oi", "👋 Olá! Bem-vindo ao suporte técnico.\r\nSelecione uma das opções para abrir um chamado:\r\n1️⃣ 📡 Suporte Técnico, Servidor e Banco de Dados\r\n2️⃣ 🖥️ Problemas com computador ou sistema\r\n3️⃣ 📧 Erro no E-mail ou Outlook\r\n4️⃣ 🔒 Solicitação de acesso ou permissões\r\n5️⃣ 🖨️ Problemas com impressora\r\n6️⃣ 🌐 Internet ou conectividade\r\n7️⃣ 🛠️ Solicitação de equipamento\r\n8️⃣ 🏢 Infraestrutura e manutenção\r\n9️⃣ 📦 Solicitação de materiais\r\n🔟 ❓ Outro problema, descreva sua necessidade." },
{ "olá", "👋 Olá! Bem-vindo ao suporte técnico.\r\nSelecione uma das opções para abrir um chamado:\r\n1️⃣ 📡 Suporte Técnico, Servidor e Banco de Dados\r\n2️⃣ 🖥️ Problemas com computador ou sistema\r\n3️⃣ 📧 Erro no E-mail ou Outlook\r\n4️⃣ 🔒 Solicitação de acesso ou permissões\\r\\n5️⃣ 🖨️ Problemas com impressora\r\n6️⃣ 🌐 Internet ou conectividade\r\n7️⃣ 🛠️ Solicitação de equipamento\r\n8️⃣ 🏢 Infraestrutura e manutenção\r\n9️⃣ 📦 Solicitação de materiais\r\n🔟 ❓ Outro problema, descreva sua necessidade. \r\n\r\n\r\nOlá! 😊 Como posso ajudar hoje? Digite o número da opção desejada (1 a 10)." },
{ "bom dia", "👋 Olá! Bem-vindo ao suporte técnico.\r\nSelecione uma das opções para abrir um chamado:\r\n1️⃣ 📡 Suporte Técnico, Servidor e Banco de Dados\r\n2️⃣ 🖥️ Problemas com computador ou sistema\r\n3️⃣ 📧 Erro no E-mail ou Outlook\r\n4️⃣ 🔒 Solicitação de acesso ou permissões\\r\\n5️⃣ 🖨️ Problemas com impressora\r\n6️⃣ 🌐 Internet ou conectividade\r\n7️⃣ 🛠️ Solicitação de equipamento\r\n8️⃣ 🏢 Infraestrutura e manutenção\r\n9️⃣ 📦 Solicitação de materiais\r\n🔟 ❓ Outro problema, descreva sua necessidade. \r\n\r\n\r\n☀️ Bom dia! Deseja abrir um chamado? Digite de 1 a 10 conforme o tipo de problema." },
{ "boa tarde", "👋 Olá! Bem-vindo ao suporte técnico.\r\nSelecione uma das opções para abrir um chamado:\r\n1️⃣ 📡 Suporte Técnico, Servidor e Banco de Dados\r\n2️⃣ 🖥️ Problemas com computador ou sistema\r\n3️⃣ 📧 Erro no E-mail ou Outlook\r\n4️⃣ 🔒 Solicitação de acesso ou permissões\\r\\n5️⃣ 🖨️ Problemas com impressora\r\n6️⃣ 🌐 Internet ou conectividade\r\n7️⃣ 🛠️ Solicitação de equipamento\r\n8️⃣ 🏢 Infraestrutura e manutenção\r\n9️⃣ 📦 Solicitação de materiais\r\n🔟 ❓ Outro problema, descreva sua necessidade. \r\n\r\n\r\n 🌇 Boa tarde! Informe o número da opção desejada para abrir seu chamado." },
{ "boa noite", "👋 Olá! Bem-vindo ao suporte técnico.\r\nSelecione uma das opções para abrir um chamado:\r\n1️⃣ 📡 Suporte Técnico, Servidor e Banco de Dados\r\n2️⃣ 🖥️ Problemas com computador ou sistema\r\n3️⃣ 📧 Erro no E-mail ou Outlook\r\n4️⃣ 🔒 Solicitação de acesso ou permissões\\r\\n5️⃣ 🖨️ Problemas com impressora\r\n6️⃣ 🌐 Internet ou conectividade\r\n7️⃣ 🛠️ Solicitação de equipamento\r\n8️⃣ 🏢 Infraestrutura e manutenção\r\n9️⃣ 📦 Solicitação de materiais\r\n🔟 ❓ Outro problema, descreva sua necessidade. \r\n\r\n\r\n🌙 Boa noite! Digite o número da opção que corresponde ao seu problema." },
{ "tudo bem", "👋 Olá! Bem-vindo ao suporte técnico.\r\nSelecione uma das opções para abrir um chamado:\r\n1️⃣ 📡 Suporte Técnico, Servidor e Banco de Dados\r\n2️⃣ 🖥️ Problemas com computador ou sistema\r\n3️⃣ 📧 Erro no E-mail ou Outlook\r\n4️⃣ 🔒 Solicitação de acesso ou permissões\\r\\n5️⃣ 🖨️ Problemas com impressora\r\n6️⃣ 🌐 Internet ou conectividade\r\n7️⃣ 🛠️ Solicitação de equipamento\r\n8️⃣ 🏢 Infraestrutura e manutenção\r\n9️⃣ 📦 Solicitação de materiais\r\n🔟 ❓ Outro problema, descreva sua necessidade. \r\n\r\n\r\nTudo ótimo! 😄 Digite o número do problema (1 a 10) para que eu possa ajudá-lo." }


};

private Dictionary<string, string> respostas2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)

{
// OPÇÕES 1 A 10 Etapa2
{ "1", "Entendido! ⚙️ Informe se o problema está relacionado a:\r\n1- servidor, \r\n2- banco de dados." },
{ "2", "Ok! 💻 Informe se o problema é no: \r\n1- sistema operacional \r\n2- software específico" },
{ "3", "✉️ Certo! Informe se o erro ocorre: \r\n1- enviar e-mail \r\n2- receber e-mail" },
{ "4", "🔐 Entendido! Informe se deseja: \r\n1- criar novo acesso \r\n2- alterar permissões" },
{ "5", "🖨️ Tudo bem! Informe se o problema é: \r\n1- imprimir \r\n2- digitalizar" },
{ "6", "🌐 Certo! Informe se está usando: \r\n1- Wi-Fi \r\n2- cabo de rede \r\n3- o problema afeta todos os dispositivos ou apenas o seu." },
{ "7", "🧰 Ok! Informe o tipo de equipamento necessário, a quantidade e o motivo da solicitação." },
{ "8", "🏗️ Entendido! O problema é relacionado a infraestrutura física ou manutenção de equipamentos? Descreva o local e a falha observada." },
{ "9", "📦 Certo! Informe quais materiais precisa, a quantidade e o motivo da solicitação." },
{ "10", "❓ Sem problema! Descreva o problema com o máximo de detalhes: equipamento/sistema envolvido, início do problema e impacto." },


};

private Dictionary<string, string> respostas3 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)

{
// OPÇÕES 1 A 10 Etapa 3.1
{ "1", "Verifique se o computador está ligado e conectado à rede.\r\nVeja se outros colegas também têm o problema (pode ser geral).  \r\n\r\n1- Não tive sucesso, descrever ocorrência." },
{ "2", "Confirme se você consegue abrir outros sistemas.\r\nAnote a mensagem de erro para informar ao suporte. \r\n\r\n1- Não tive sucesso, descrever ocorrência."},

};


private Dictionary<string, string> respostas31 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)

{
// OPÇÕES 1 A 10 Etapa 3.2


{ "1", "Reinicie o computador (resolve muitos problemas simples).\r\nVerifique se os cabos estão conectados corretamente.   \r\n\r\n1- Não tive sucesso, descrever ocorrência." },
{"2","feche e abra novamente. Veja se há atualizações pendentes (Windows Update.\r\n\r\n1- Não tive sucesso, descrever ocorrência."}

};
            private Dictionary<string, string> respostas32 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)

{
// OPÇÕES 1 A 10 Etapa 3.3
{ "1", "Confira se a internet está funcionando (abra um site).\r\nVerifique se o espaço da caixa de e-mail não está cheio.  \r\n\r\n1- Não tive sucesso, descrever ocorrência." },
{ "2", "Tente sair e entrar novamente no Outlook.\r\nAnote qualquer mensagem de erro. \r\n\r\n1- Não tive sucesso, descrever ocorrência."},

};

            private Dictionary<string, string> respostas33 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)

{
// OPÇÕES 1 A 10 Etapa 3.4
{ "1", "Navegar até a tela de cadastro e realizar o processo.  \r\n\r\n1- Não tive sucesso, descrever ocorrência." },
{ "2", "Aguarde para que um de nossos administradores realize a elevação de acesso, ele entrara em contato!  \r\n\r\n1- Não tive sucesso, descrever ocorrência." },

};

            private Dictionary<string, string> respostas34 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)

{
// OPÇÕES 1 A 10 Etapa 3.5
{ "1", "Confira se a impressora está ligada e com papel.\r\nVerifique se está conectada (cabo ou Wi-Fi).\r\nReinicie a impressora e o computador.\r\nVeja se há mensagem de erro no visor.  \r\n\r\n1- Não tive sucesso, descrever ocorrência." },
{ "2", "Confira se a impressora está ligada.\r\nReinicie a impressora e o computador.\r\nVeja se há mensagem de erro no visor.  \r\n\r\n1- Não tive sucesso, descrever ocorrência." },


};

            private Dictionary<string, string> respostas35 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)

{
// OPÇÕES 1 A 10 Etapa 3.6
{ "1", "Reinicie o computador e o modem/roteador.\r\nVerifique se o cabo está bem conectado ou se o Wi-Fi está ativo.  \r\n\r\n1- Não tive sucesso, descrever ocorrência." },
{ "2", "Teste outro site ou dispositivo (para saber se é geral).\r\nVeja se as luzes do modem estão acesas normalmente. \r\n\r\n1- Não tive sucesso, descrever ocorrência."},

};

            private Dictionary<string, string> respostas36 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)

{
// OPÇÕES 1 A 10 Etapa 3.7
{ "1", "..." },


};

            private Dictionary<string, string> respostas37 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)

{
// OPÇÕES 1 A 10 Etapa 3.8
{ "1", "..." },


};

            private Dictionary<string, string> respostas38 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)

{
// OPÇÕES 1 A 10 Etapa 3.9
{ "1", "..." },


};





            public string ObterResposta(string mensagemUsuario)
            {

                switch (etapa) 
                { 
                
                    case 1:

                      
                        foreach (var palavra in respostas.Keys)
                        {
                            if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                            {
                                etapa++;

                                    return respostas[palavra];

                            }
                            else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                            {
                                etapa++;
                                return respostas[palavra];
                            }

                        }
                       

                        break;

                    case 2:

                        foreach (var palavra in respostas2.Keys)
                        {
                            if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                            {

                                
                                etapa++;
                                OpçãoSelecionada = mensagemUsuario;
                                return respostas2[palavra];

                            }
                            else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                            {
                                etapa++;
                                OpçãoSelecionada = mensagemUsuario;
                                return respostas2[palavra];
                                



                            }

                           
        

                        }


                 

                        break;

                    case 3:



                        switch (OpçãoSelecionada)

                        {

                            case "1":

                                switch (mensagemUsuario) 
                                
                                {

                                    case "1":

                                        problema = "servidor".ToLower();

                                        break;

                                    case "2":

                                        problema = "banco de dados".ToLower();

                                        break;


                                  
                                
                                }


                             
                                foreach (var palavra in respostas3.Keys)
                                    {
                                        if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                        {
                                        etapa++;
                                        return respostas3[palavra];

                                        }
                                        else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                        {
                                        etapa++;
                                        return respostas3[palavra];




                                        }







                                    }

                               

                                break;

                            case "2":

                                switch (mensagemUsuario)

                                {

                                    case "1":

                                        problema = "sistema operacional".ToLower();

                                        break;

                                    case "2":

                                        problema = "software específico".ToLower();

                                        break;
                               
                                }


                                foreach (var palavra in respostas31.Keys)
                                {
                                    if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {
                                        etapa++;
                                        return respostas31[palavra];

                                    }
                                    else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {

                                        etapa++;
                                        return respostas31[palavra];




                                    }
                                
                                }


                                break;

                            case "3":

                                switch (mensagemUsuario)

                                {

                                    case "1":

                                        problema = "enviar e-mail".ToLower();

                                        break;

                                    case "2":

                                        problema = "receber e-mail".ToLower();

                                        break;
                                 
                                }

                                foreach (var palavra in respostas32.Keys)
                                {
                                    if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {
                                        etapa++;
                                        return respostas32[palavra];

                                    }
                                    else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {


                                        etapa++;
                                        return respostas32[palavra];




                                    }
                                    
                                }

                        

                                break;

                            case "4":

                                switch (mensagemUsuario)

                                {

                                    case "1":

                                        problema = "criar novo acesso".ToLower();

                                        break;

                                    case "2":

                                        problema = "alterar permissões".ToLower();

                                        break;
                                    
                                }

                                foreach (var palavra in respostas33.Keys)
                                {
                                    if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {

                                        etapa++;
                                        return respostas33[palavra];

                                    }
                                    else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {

                                        etapa++;
                                        return respostas33[palavra];




                                    }
                                 
                                }


                                break;

                            case "5":

                                switch (mensagemUsuario)

                                {

                                    case "1":

                                        problema = "imprimir".ToLower();

                                        break;

                                    case "2":

                                        problema = "digitalizar".ToLower();

                                        break;
                                    
                                }

                                foreach (var palavra in respostas34.Keys)
                                {
                                    if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {
                                        etapa++;
                                        return respostas34[palavra];

                                    }
                                    else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {

                                        etapa++;
                                        return respostas34[palavra];




                                    }
                                   
                                }


                                break;

                            case "6":

                                switch (mensagemUsuario)

                                {

                                    case "1":

                                        problema = "Wi-Fi".ToLower();

                                        break;

                                    case "2":

                                        problema = "cabo de rede".ToLower();

                                        break;

                                    case "3":

                                        problema = "todos os dispositivos".ToLower();

                                        break;
                                  
                                }

                                foreach (var palavra in respostas35.Keys)
                                {
                                    if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {
                                        etapa++;
                                        return respostas35[palavra];

                                    }
                                    else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {

                                        etapa++;
                                        return respostas35[palavra];




                                    }
                                
                                }


                                break;

                            case "7":


                                problema = "infraestrutura física".ToLower();

                                foreach (var palavra in respostas36.Keys)
                                {
                                    if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {
                                        etapa++;
                                        return respostas36[palavra];

                                    }
                                    else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {

                                        etapa++;
                                        return respostas36[palavra];




                                    }
                                
                                }


                                break;

                            case "8":

                                problema = "Solicitação de Materiais".ToLower();

                                foreach (var palavra in respostas37.Keys)
                                {
                                    if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {
                                        etapa++;
                                        return respostas37[palavra];

                                    }
                                    else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {

                                        etapa++;
                                        return respostas37[palavra];




                                    }
                                
                                }


                                break;

                            case "9":

                                problema = "Outros".ToLower();

                                foreach (var palavra in respostas38.Keys)
                                {
                                    if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {
                                        etapa++;
                                        return respostas38[palavra];

                                    }
                                    else if (mensagemUsuario.ToLower().Contains(palavra.ToLower()))
                                    {

                                        etapa++;
                                        return respostas38[palavra];




                                    }
                                  
                                }


                                break;

                            default:

                                return "Digite o número da opção desejada.";

                        }

                    

                        break;


                    case 4:



                        switch (mensagemUsuario)
                        
                        {

                            case "1":


                                etapa++;
                                return "Pode falar";


                            default:

                                return "Digite o número da opção desejada.";





                        }


                        


                       


                        break;

                    case 5:

                        descricao = mensagemUsuario;
                        etapa = 1;

                        encaminharchamado novochamado  = new encaminharchamado();

                        novochamado.ADMchamado();
                        
                        int returno = novochamado.SalvarChamado();
                        novochamado.SubirChat(returno);



                        //nomeTecnico = null;
                        // emailTecnico = null;
                        return "Seu chamado foi aberto e encaminhado para o Técnico: " + novochamado.nomeTecnico + " \r\n\r\n Aguarde o retorno do técnico!";
                        
                     

                    default:

                        return "Digite o número da opção desejada (1 a 10).";
                }

          

                return "Por favor, selecionar uma das opções!";

            

            }

            
        }

        class encaminharchamado {

          string emailTecnico
            { get; set; }

           public string nomeTecnico { get; set; }

            public encaminharchamado() 
            
            {

            
            }


            public void ADMchamado()
            {

          

                string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";
                string query = @"

SELECT TOP 1
    t.Nome,
    t.Email
FROM dbo.Logigg AS t
LEFT JOIN dbo.Chamados AS c
       ON LTRIM(RTRIM(c.TecnicoEmail)) = LTRIM(RTRIM(t.Email))
WHERE t.Acesso IN ('Administrador', 'Administrador')
GROUP BY t.Nome, t.Email
ORDER BY COUNT(c.IdChamado) ASC;
;
";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {

                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            nomeTecnico = reader["Nome"].ToString();
                            emailTecnico = reader["Email"].ToString();
                        }
                    }




                }
            }

            public int SalvarChamado()
            {
                int idChamadoGerado = 0;

                string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";

                string query = "INSERT INTO Chamados ( NumeroChamado,\r\n Status,\r\n DataAbertura,\r\n Prioridade,\r\n TipoProblema,\r\n Descricao,\r\n NomeSolicitante,\r\n EmailSolicitante,\r\n TelefoneSolicitante,\r\n TecnicoResponsavel,\r\n TecnicoEmail,\r\n VisualizaçãoNotificação\r\n)\r\nOUTPUT INSERTED.IdChamado  VALUES (\r\n 'CH-2025-0001',\r\n 'Aberto',\r\n @DataAbertura,\r\n 'Média',\r\n @TipoProblema,\r\n @Descricao, @NomeUsuario,\r\n @EmailUsuario,\r\n @TelefoneUsuario,\r\n @TecnicoResponsavel,\r\n @EmailTecnico,\r\n 'false'\r\n);\r\n";

                Sql Busca = new Sql(dados.email, dados.senha);
                Busca.SqlLogado(dados.email, dados.senha);

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@TipoProblema", problema); cmd.Parameters.AddWithValue("@Descricao", descricao); cmd.Parameters.AddWithValue("@TecnicoResponsavel", nomeTecnico); cmd.Parameters.AddWithValue("@EmailTecnico", emailTecnico); cmd.Parameters.AddWithValue("@EmailUsuario", Busca.emailRetornado); cmd.Parameters.AddWithValue("@NomeUsuario", Busca.nomeRetornado); cmd.Parameters.AddWithValue("@TelefoneUsuario", Busca.telefoneRetornado); cmd.Parameters.AddWithValue("@DataAbertura", DateTime.Today);

                            // 🔥 PEGANDO O ID RETORNADO
                            idChamadoGerado = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }

                    Console.WriteLine("Chamado salvo com ID: " + idChamadoGerado);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erro ao inserir dados: " + ex.Message);
                }

                return idChamadoGerado;
            }

            public void SubirChat(int chamado)
            {
                Sql Busca = new Sql(dados.email, dados.senha);
                Busca.SqlLogado(dados.email, dados.senha);

                string titulo = "Ch-" + Busca.emailRetornado + "-" + chamado.ToString();

                string connectionString = "Server=localhost;Database=LoginDB;Trusted_Connection=True";

                string query = "INSERT INTO Conversations(Title, ChamadoId, Usuario, Adm) VALUES (@Titulo, @Chamado, @Usuario, @Adm)";
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Titulo", titulo);
                            cmd.Parameters.AddWithValue("@Chamado", chamado);
                            cmd.Parameters.AddWithValue("@Usuario", Busca.emailRetornado); // usuário correto
                            cmd.Parameters.AddWithValue("@Adm", emailTecnico);             // técnico responsável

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

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TbMensagemChat_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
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

            etapa = 1;

            this.Close();

            
        

       

        
        
        }
        private void TelaChat_Load(object sender, EventArgs e)
        {
    
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void BtMensagensOpções_MouseLeave(object sender, EventArgs e)
        {
            TelaDeChamados ContarNovosChamado = new TelaDeChamados();
            label3.Text = (String)ContarNovosChamado.ContarNovosChamados().ToString();
        }

        private void BtPerfilOpções_MouseLeave(object sender, EventArgs e)
        {
            TelaDeChamados ContarNovosChamado = new TelaDeChamados();
            label3.Text = (String)ContarNovosChamado.ContarNovosChamados().ToString();
        }

        private void TelaChat_FormClosed(object sender, FormClosedEventArgs e)
        {

            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show(
                    "Tem certeza que deseja sair?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question


                );
                Sql Busca = new Sql(dados.email, dados.senha);

              
                Busca.AtualizarLogado(1);

            }

        }
    }
}
