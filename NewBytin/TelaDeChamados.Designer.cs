namespace NewBytin
{
    partial class TelaDeChamados
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TelaDeChamados));
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.PnChat = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.flpChat = new System.Windows.Forms.FlowLayoutPanel();
            this.button2 = new System.Windows.Forms.Button();
            this.TbEmailLogin = new System.Windows.Forms.TextBox();
            this.BtOpçõesChat = new System.Windows.Forms.Button();
            this.PnOpçõesChat = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.BtOpçõesSair = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.BtPerfilOpções = new System.Windows.Forms.Button();
            this.BtNotificaçõesOpções = new System.Windows.Forms.Button();
            this.BtChamadasOpções = new System.Windows.Forms.Button();
            this.BtMensagensOpções = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.PnChat.SuspendLayout();
            this.PnOpçõesChat.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.PnChat);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.TbEmailLogin);
            this.panel1.Controls.Add(this.BtOpçõesChat);
            this.panel1.Controls.Add(this.PnOpçõesChat);
            this.panel1.Location = new System.Drawing.Point(-5, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1476, 653);
            this.panel1.TabIndex = 2;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // comboBox1
            // 
            this.comboBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBox1.BackColor = System.Drawing.Color.Black;
            this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBox1.ForeColor = System.Drawing.Color.White;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Aberto",
            "Em  Andamento",
            "Concluído"});
            this.comboBox1.Location = new System.Drawing.Point(1242, 9);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(143, 21);
            this.comboBox1.TabIndex = 11;
            this.comboBox1.Visible = false;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(343, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(172, 20);
            this.label4.TabIndex = 10;
            this.label4.Text = "Unidade de Chamados";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(278, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(70, 48);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // PnChat
            // 
            this.PnChat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PnChat.BackColor = System.Drawing.Color.Transparent;
            this.PnChat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PnChat.Controls.Add(this.panel6);
            this.PnChat.Controls.Add(this.flpChat);
            this.PnChat.Location = new System.Drawing.Point(273, 124);
            this.PnChat.Name = "PnChat";
            this.PnChat.Size = new System.Drawing.Size(1200, 526);
            this.PnChat.TabIndex = 8;
            this.PnChat.Paint += new System.Windows.Forms.PaintEventHandler(this.PnChat_Paint);
            // 
            // panel6
            // 
            this.panel6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel6.BackColor = System.Drawing.Color.White;
            this.panel6.Location = new System.Drawing.Point(3, 22);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1194, 5);
            this.panel6.TabIndex = 2;
            // 
            // flpChat
            // 
            this.flpChat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpChat.AutoScroll = true;
            this.flpChat.BackColor = System.Drawing.Color.Transparent;
            this.flpChat.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpChat.Location = new System.Drawing.Point(3, 38);
            this.flpChat.Name = "flpChat";
            this.flpChat.Size = new System.Drawing.Size(1189, 485);
            this.flpChat.TabIndex = 1;
            this.flpChat.WrapContents = false;
            this.flpChat.Paint += new System.Windows.Forms.PaintEventHandler(this.flpChat_Paint);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button2.BackgroundImage")));
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.ForeColor = System.Drawing.Color.Transparent;
            this.button2.Location = new System.Drawing.Point(1153, 7);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(40, 21);
            this.button2.TabIndex = 5;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // TbEmailLogin
            // 
            this.TbEmailLogin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TbEmailLogin.BackColor = System.Drawing.Color.Black;
            this.TbEmailLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TbEmailLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbEmailLogin.ForeColor = System.Drawing.Color.LightGray;
            this.TbEmailLogin.Location = new System.Drawing.Point(586, 9);
            this.TbEmailLogin.Multiline = true;
            this.TbEmailLogin.Name = "TbEmailLogin";
            this.TbEmailLogin.Size = new System.Drawing.Size(561, 17);
            this.TbEmailLogin.TabIndex = 4;
            this.TbEmailLogin.Text = "Buscar pelo número do chamado";
            this.TbEmailLogin.Click += new System.EventHandler(this.TbEmailLogin_Click);
            this.TbEmailLogin.TextChanged += new System.EventHandler(this.TbEmailLogin_TextChanged);
            // 
            // BtOpçõesChat
            // 
            this.BtOpçõesChat.BackColor = System.Drawing.Color.Transparent;
            this.BtOpçõesChat.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtOpçõesChat.BackgroundImage")));
            this.BtOpçõesChat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtOpçõesChat.FlatAppearance.BorderSize = 0;
            this.BtOpçõesChat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.BtOpçõesChat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.BtOpçõesChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtOpçõesChat.Location = new System.Drawing.Point(226, 0);
            this.BtOpçõesChat.Name = "BtOpçõesChat";
            this.BtOpçõesChat.Size = new System.Drawing.Size(38, 33);
            this.BtOpçõesChat.TabIndex = 7;
            this.BtOpçõesChat.UseVisualStyleBackColor = false;
            this.BtOpçõesChat.Click += new System.EventHandler(this.BtOpçõesChat_Click);
            // 
            // PnOpçõesChat
            // 
            this.PnOpçõesChat.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.PnOpçõesChat.BackColor = System.Drawing.Color.Transparent;
            this.PnOpçõesChat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PnOpçõesChat.Controls.Add(this.label3);
            this.PnOpçõesChat.Controls.Add(this.BtOpçõesSair);
            this.PnOpçõesChat.Controls.Add(this.button1);
            this.PnOpçõesChat.Controls.Add(this.label2);
            this.PnOpçõesChat.Controls.Add(this.label1);
            this.PnOpçõesChat.Controls.Add(this.panel5);
            this.PnOpçõesChat.Controls.Add(this.panel3);
            this.PnOpçõesChat.Controls.Add(this.panel2);
            this.PnOpçõesChat.Controls.Add(this.BtPerfilOpções);
            this.PnOpçõesChat.Controls.Add(this.BtNotificaçõesOpções);
            this.PnOpçõesChat.Controls.Add(this.BtChamadasOpções);
            this.PnOpçõesChat.Controls.Add(this.BtMensagensOpções);
            this.PnOpçõesChat.Controls.Add(this.panel4);
            this.PnOpçõesChat.Location = new System.Drawing.Point(0, 0);
            this.PnOpçõesChat.Name = "PnOpçõesChat";
            this.PnOpçõesChat.Size = new System.Drawing.Size(230, 653);
            this.PnOpçõesChat.TabIndex = 6;
            this.PnOpçõesChat.Paint += new System.Windows.Forms.PaintEventHandler(this.PnOpçõesChat_Paint);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.DarkRed;
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(103, 110);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 21;
            this.label3.Text = "label3";
            // 
            // BtOpçõesSair
            // 
            this.BtOpçõesSair.BackColor = System.Drawing.Color.Transparent;
            this.BtOpçõesSair.FlatAppearance.BorderSize = 0;
            this.BtOpçõesSair.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.BtOpçõesSair.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.BtOpçõesSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtOpçõesSair.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtOpçõesSair.ForeColor = System.Drawing.Color.White;
            this.BtOpçõesSair.Location = new System.Drawing.Point(3, -4);
            this.BtOpçõesSair.Name = "BtOpçõesSair";
            this.BtOpçõesSair.Size = new System.Drawing.Size(149, 38);
            this.BtOpçõesSair.TabIndex = 20;
            this.BtOpçõesSair.Text = "Sair";
            this.BtOpçõesSair.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtOpçõesSair.UseVisualStyleBackColor = false;
            this.BtOpçõesSair.Click += new System.EventHandler(this.BtOpçõesSair_Click);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button1.BackgroundImage")));
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(13, 531);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(37, 27);
            this.button1.TabIndex = 9;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(82, 601);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 9);
            this.label2.TabIndex = 19;
            this.label2.Text = "label2";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(82, 581);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 15);
            this.label1.TabIndex = 18;
            this.label1.Text = "label1";
            // 
            // panel5
            // 
            this.panel5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.panel5.BackColor = System.Drawing.Color.Transparent;
            this.panel5.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel5.BackgroundImage")));
            this.panel5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel5.Location = new System.Drawing.Point(15, 581);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(61, 62);
            this.panel5.TabIndex = 17;
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel3.BackgroundImage")));
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel3.Location = new System.Drawing.Point(158, 124);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(21, 16);
            this.panel3.TabIndex = 16;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.Gray;
            this.panel2.Location = new System.Drawing.Point(8, 244);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(273, 8);
            this.panel2.TabIndex = 15;
            // 
            // BtPerfilOpções
            // 
            this.BtPerfilOpções.BackColor = System.Drawing.Color.Transparent;
            this.BtPerfilOpções.FlatAppearance.BorderSize = 0;
            this.BtPerfilOpções.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.BtPerfilOpções.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.BtPerfilOpções.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtPerfilOpções.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtPerfilOpções.ForeColor = System.Drawing.Color.DimGray;
            this.BtPerfilOpções.Location = new System.Drawing.Point(3, 196);
            this.BtPerfilOpções.Name = "BtPerfilOpções";
            this.BtPerfilOpções.Size = new System.Drawing.Size(149, 38);
            this.BtPerfilOpções.TabIndex = 14;
            this.BtPerfilOpções.Text = "Perfil";
            this.BtPerfilOpções.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtPerfilOpções.UseVisualStyleBackColor = false;
            this.BtPerfilOpções.Click += new System.EventHandler(this.BtPerfilOpções_Click);
            this.BtPerfilOpções.MouseEnter += new System.EventHandler(this.BtPerfilOpções_MouseEnter);
            // 
            // BtNotificaçõesOpções
            // 
            this.BtNotificaçõesOpções.BackColor = System.Drawing.Color.Transparent;
            this.BtNotificaçõesOpções.FlatAppearance.BorderSize = 0;
            this.BtNotificaçõesOpções.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.BtNotificaçõesOpções.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.BtNotificaçõesOpções.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtNotificaçõesOpções.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtNotificaçõesOpções.ForeColor = System.Drawing.Color.DimGray;
            this.BtNotificaçõesOpções.Location = new System.Drawing.Point(3, 154);
            this.BtNotificaçõesOpções.Name = "BtNotificaçõesOpções";
            this.BtNotificaçõesOpções.Size = new System.Drawing.Size(149, 36);
            this.BtNotificaçõesOpções.TabIndex = 13;
            this.BtNotificaçõesOpções.Text = "Notificações";
            this.BtNotificaçõesOpções.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtNotificaçõesOpções.UseVisualStyleBackColor = false;
            this.BtNotificaçõesOpções.Click += new System.EventHandler(this.BtNotificaçõesOpções_Click);
            this.BtNotificaçõesOpções.MouseEnter += new System.EventHandler(this.BtNotificaçõesOpções_MouseEnter);
            // 
            // BtChamadasOpções
            // 
            this.BtChamadasOpções.BackColor = System.Drawing.Color.Transparent;
            this.BtChamadasOpções.FlatAppearance.BorderSize = 0;
            this.BtChamadasOpções.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.BtChamadasOpções.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.BtChamadasOpções.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtChamadasOpções.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtChamadasOpções.ForeColor = System.Drawing.Color.White;
            this.BtChamadasOpções.Location = new System.Drawing.Point(3, 110);
            this.BtChamadasOpções.Name = "BtChamadasOpções";
            this.BtChamadasOpções.Size = new System.Drawing.Size(149, 38);
            this.BtChamadasOpções.TabIndex = 12;
            this.BtChamadasOpções.Text = "Chamados";
            this.BtChamadasOpções.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtChamadasOpções.UseVisualStyleBackColor = false;
            this.BtChamadasOpções.Click += new System.EventHandler(this.BtChamadasOpções_Click);
            this.BtChamadasOpções.MouseEnter += new System.EventHandler(this.BtChamadasOpções_MouseEnter);
            // 
            // BtMensagensOpções
            // 
            this.BtMensagensOpções.BackColor = System.Drawing.Color.Transparent;
            this.BtMensagensOpções.FlatAppearance.BorderSize = 0;
            this.BtMensagensOpções.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.BtMensagensOpções.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.BtMensagensOpções.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtMensagensOpções.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtMensagensOpções.ForeColor = System.Drawing.Color.Gray;
            this.BtMensagensOpções.Location = new System.Drawing.Point(3, 66);
            this.BtMensagensOpções.Name = "BtMensagensOpções";
            this.BtMensagensOpções.Size = new System.Drawing.Size(149, 38);
            this.BtMensagensOpções.TabIndex = 11;
            this.BtMensagensOpções.Text = "Mensagens";
            this.BtMensagensOpções.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtMensagensOpções.UseVisualStyleBackColor = false;
            this.BtMensagensOpções.Click += new System.EventHandler(this.BtMensagensOpções_Click);
            this.BtMensagensOpções.MouseEnter += new System.EventHandler(this.BtMensagensOpções_MouseEnter);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Transparent;
            this.panel4.Location = new System.Drawing.Point(12, 852);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(275, 8);
            this.panel4.TabIndex = 6;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // TelaDeChamados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1472, 654);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "TelaDeChamados";
            this.Text = "TelaDeChamados";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.TelaDeChamados_FormClosed);
            this.Load += new System.EventHandler(this.TelaDeChamados_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.PnChat.ResumeLayout(false);
            this.PnOpçõesChat.ResumeLayout(false);
            this.PnOpçõesChat.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtOpçõesChat;
        private System.Windows.Forms.Panel PnOpçõesChat;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button BtOpçõesSair;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button BtPerfilOpções;
        private System.Windows.Forms.Button BtNotificaçõesOpções;
        private System.Windows.Forms.Button BtChamadasOpções;
        private System.Windows.Forms.Button BtMensagensOpções;
        private System.Windows.Forms.Panel PnChat;
        private System.Windows.Forms.FlowLayoutPanel flpChat;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox TbEmailLogin;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.ComboBox comboBox1;
        public System.Windows.Forms.Label label3;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}