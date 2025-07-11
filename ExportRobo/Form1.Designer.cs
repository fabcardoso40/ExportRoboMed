namespace ExportRobo
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.abrirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.tmrDUE = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pararConsultaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iniciarConsultaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.testarEnvioMinervaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.enviarTesteLPCOToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgLpco = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progresso = new System.Windows.Forms.ToolStripProgressBar();
            this.statusTempo = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblConsultas = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblUltimaConsulta = new System.Windows.Forms.ToolStripStatusLabel();
            this.dgDUE = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnConsultarDeadLineLPCO = new System.Windows.Forms.Button();
            this.btnConsultarLPCO = new System.Windows.Forms.Button();
            this.btnListarLPCO = new System.Windows.Forms.Button();
            this.txtLpco = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnConsultarSD = new System.Windows.Forms.Button();
            this.txtRUC = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDUE = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlTotalDUE = new System.Windows.Forms.Panel();
            this.lblWebHooks = new System.Windows.Forms.Label();
            this.progressWebHooks = new System.Windows.Forms.ProgressBar();
            this.lblDeadLineLPCO = new System.Windows.Forms.Label();
            this.pgrDeadLineDia = new System.Windows.Forms.ProgressBar();
            this.lblAverbado = new System.Windows.Forms.Label();
            this.progressBar3 = new System.Windows.Forms.ProgressBar();
            this.label4 = new System.Windows.Forms.Label();
            this.progressBar2 = new System.Windows.Forms.ProgressBar();
            this.label3 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblLPCOTodos = new System.Windows.Forms.Label();
            this.pgrDeadLineTodos = new System.Windows.Forms.ProgressBar();
            this.tmrAverbado = new System.Windows.Forms.Timer(this.components);
            this.tmrLPCO = new System.Windows.Forms.Timer(this.components);
            this.tmrWebHooks = new System.Windows.Forms.Timer(this.components);
            this.tmrLPCOManual = new System.Windows.Forms.Timer(this.components);
            this.contextMenuStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgLpco)).BeginInit();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDUE)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.pnlTotalDUE.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.abrirToolStripMenuItem,
            this.sairToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(112, 52);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // abrirToolStripMenuItem
            // 
            this.abrirToolStripMenuItem.Name = "abrirToolStripMenuItem";
            this.abrirToolStripMenuItem.Size = new System.Drawing.Size(111, 24);
            this.abrirToolStripMenuItem.Text = "Abrir";
            this.abrirToolStripMenuItem.Click += new System.EventHandler(this.abrirToolStripMenuItem_Click);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(111, 24);
            this.sairToolStripMenuItem.Text = "Sair";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.ContextMenuStrip = this.contextMenuStrip1;
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "RobotExport";
            this.notifyIcon1.Visible = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(953, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pararConsultaToolStripMenuItem,
            this.iniciarConsultaToolStripMenuItem,
            this.testarEnvioMinervaToolStripMenuItem,
            this.enviarTesteLPCOToolStripMenuItem});
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(60, 26);
            this.menuToolStripMenuItem.Text = "Menu";
            // 
            // pararConsultaToolStripMenuItem
            // 
            this.pararConsultaToolStripMenuItem.Name = "pararConsultaToolStripMenuItem";
            this.pararConsultaToolStripMenuItem.Size = new System.Drawing.Size(226, 26);
            this.pararConsultaToolStripMenuItem.Text = "Parar Consulta";
            this.pararConsultaToolStripMenuItem.Click += new System.EventHandler(this.pararConsultaToolStripMenuItem_Click);
            // 
            // iniciarConsultaToolStripMenuItem
            // 
            this.iniciarConsultaToolStripMenuItem.Name = "iniciarConsultaToolStripMenuItem";
            this.iniciarConsultaToolStripMenuItem.Size = new System.Drawing.Size(226, 26);
            this.iniciarConsultaToolStripMenuItem.Text = "Iniciar Consulta";
            this.iniciarConsultaToolStripMenuItem.Click += new System.EventHandler(this.iniciarConsultaToolStripMenuItem_Click);
            // 
            // testarEnvioMinervaToolStripMenuItem
            // 
            this.testarEnvioMinervaToolStripMenuItem.Name = "testarEnvioMinervaToolStripMenuItem";
            this.testarEnvioMinervaToolStripMenuItem.Size = new System.Drawing.Size(226, 26);
            this.testarEnvioMinervaToolStripMenuItem.Text = "testar envio minerva";
            this.testarEnvioMinervaToolStripMenuItem.Click += new System.EventHandler(this.testarEnvioMinervaToolStripMenuItem_Click);
            // 
            // enviarTesteLPCOToolStripMenuItem
            // 
            this.enviarTesteLPCOToolStripMenuItem.Name = "enviarTesteLPCOToolStripMenuItem";
            this.enviarTesteLPCOToolStripMenuItem.Size = new System.Drawing.Size(226, 26);
            this.enviarTesteLPCOToolStripMenuItem.Text = "Enviar Teste LPCO";
            this.enviarTesteLPCOToolStripMenuItem.Click += new System.EventHandler(this.enviarTesteLPCOToolStripMenuItem_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 30);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(953, 356);
            this.tabControl1.TabIndex = 3;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage1.Size = new System.Drawing.Size(945, 327);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Consulta de DUE";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgLpco);
            this.panel2.Controls.Add(this.statusStrip1);
            this.panel2.Controls.Add(this.dgDUE);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(4, 288);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(937, 35);
            this.panel2.TabIndex = 6;
            // 
            // dgLpco
            // 
            this.dgLpco.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgLpco.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgLpco.Location = new System.Drawing.Point(0, -153);
            this.dgLpco.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgLpco.Name = "dgLpco";
            this.dgLpco.RowHeadersWidth = 51;
            this.dgLpco.Size = new System.Drawing.Size(937, 158);
            this.dgLpco.TabIndex = 7;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStatus,
            this.progresso,
            this.statusTempo,
            this.lblConsultas,
            this.lblUltimaConsulta});
            this.statusStrip1.Location = new System.Drawing.Point(0, 5);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip1.Size = new System.Drawing.Size(937, 30);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStatus
            // 
            this.toolStatus.Name = "toolStatus";
            this.toolStatus.Size = new System.Drawing.Size(117, 24);
            this.toolStatus.Text = "Consulta parada";
            // 
            // progresso
            // 
            this.progresso.Name = "progresso";
            this.progresso.Size = new System.Drawing.Size(400, 22);
            // 
            // statusTempo
            // 
            this.statusTempo.Name = "statusTempo";
            this.statusTempo.Size = new System.Drawing.Size(55, 24);
            this.statusTempo.Text = "Tempo";
            // 
            // lblConsultas
            // 
            this.lblConsultas.Name = "lblConsultas";
            this.lblConsultas.Size = new System.Drawing.Size(72, 24);
            this.lblConsultas.Text = "Consultas";
            // 
            // lblUltimaConsulta
            // 
            this.lblUltimaConsulta.Name = "lblUltimaConsulta";
            this.lblUltimaConsulta.Size = new System.Drawing.Size(148, 24);
            this.lblUltimaConsulta.Text = "Log última consulta...";
            // 
            // dgDUE
            // 
            this.dgDUE.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDUE.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgDUE.Location = new System.Drawing.Point(0, 0);
            this.dgDUE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgDUE.Name = "dgDUE";
            this.dgDUE.RowHeadersWidth = 51;
            this.dgDUE.Size = new System.Drawing.Size(937, 35);
            this.dgDUE.TabIndex = 5;
            this.dgDUE.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgDUE_RowPrePaint);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.pnlTotalDUE);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(937, 284);
            this.panel1.TabIndex = 5;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnConsultarDeadLineLPCO);
            this.groupBox2.Controls.Add(this.btnConsultarLPCO);
            this.groupBox2.Controls.Add(this.btnListarLPCO);
            this.groupBox2.Controls.Add(this.txtLpco);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Location = new System.Drawing.Point(8, 140);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Size = new System.Drawing.Size(425, 118);
            this.groupBox2.TabIndex = 28;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "LPCO";
            // 
            // btnConsultarDeadLineLPCO
            // 
            this.btnConsultarDeadLineLPCO.Location = new System.Drawing.Point(219, 50);
            this.btnConsultarDeadLineLPCO.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnConsultarDeadLineLPCO.Name = "btnConsultarDeadLineLPCO";
            this.btnConsultarDeadLineLPCO.Size = new System.Drawing.Size(188, 28);
            this.btnConsultarDeadLineLPCO.TabIndex = 31;
            this.btnConsultarDeadLineLPCO.Text = "Consultar DUE DeadLine";
            this.btnConsultarDeadLineLPCO.UseVisualStyleBackColor = true;
            this.btnConsultarDeadLineLPCO.Visible = false;
            // 
            // btnConsultarLPCO
            // 
            this.btnConsultarLPCO.Location = new System.Drawing.Point(219, 86);
            this.btnConsultarLPCO.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnConsultarLPCO.Name = "btnConsultarLPCO";
            this.btnConsultarLPCO.Size = new System.Drawing.Size(188, 28);
            this.btnConsultarLPCO.TabIndex = 30;
            this.btnConsultarLPCO.Text = "Consultar LPCO";
            this.btnConsultarLPCO.UseVisualStyleBackColor = true;
            this.btnConsultarLPCO.Click += new System.EventHandler(this.btnConsultarLPCO_Click_1);
            // 
            // btnListarLPCO
            // 
            this.btnListarLPCO.Location = new System.Drawing.Point(219, 15);
            this.btnListarLPCO.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnListarLPCO.Name = "btnListarLPCO";
            this.btnListarLPCO.Size = new System.Drawing.Size(188, 28);
            this.btnListarLPCO.TabIndex = 29;
            this.btnListarLPCO.Text = "Listar";
            this.btnListarLPCO.UseVisualStyleBackColor = true;
            this.btnListarLPCO.Click += new System.EventHandler(this.btnListarLPCO_Click);
            // 
            // txtLpco
            // 
            this.txtLpco.Location = new System.Drawing.Point(16, 39);
            this.txtLpco.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtLpco.Name = "txtLpco";
            this.txtLpco.Size = new System.Drawing.Size(193, 22);
            this.txtLpco.TabIndex = 28;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 21);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 16);
            this.label9.TabIndex = 27;
            this.label9.Text = "Nr. LPCO";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.btnConsultarSD);
            this.groupBox1.Controls.Add(this.txtRUC);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtDUE);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(7, 10);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(427, 123);
            this.groupBox1.TabIndex = 27;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DUE";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(220, 49);
            this.button2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(188, 28);
            this.button2.TabIndex = 27;
            this.button2.Text = "Consultar DUE DeadLine";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Visible = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(220, 84);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(188, 28);
            this.button1.TabIndex = 26;
            this.button1.Text = "Consultar DUE";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnConsultarSD_Click);
            // 
            // btnConsultarSD
            // 
            this.btnConsultarSD.Location = new System.Drawing.Point(220, 16);
            this.btnConsultarSD.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnConsultarSD.Name = "btnConsultarSD";
            this.btnConsultarSD.Size = new System.Drawing.Size(188, 28);
            this.btnConsultarSD.TabIndex = 25;
            this.btnConsultarSD.Text = "Listar";
            this.btnConsultarSD.UseVisualStyleBackColor = true;
            this.btnConsultarSD.Click += new System.EventHandler(this.btnConsultarSD_Click_1);
            // 
            // txtRUC
            // 
            this.txtRUC.Location = new System.Drawing.Point(17, 84);
            this.txtRUC.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtRUC.Name = "txtRUC";
            this.txtRUC.Size = new System.Drawing.Size(193, 22);
            this.txtRUC.TabIndex = 24;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 65);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 23;
            this.label1.Text = "Nr. RUC";
            // 
            // txtDUE
            // 
            this.txtDUE.Location = new System.Drawing.Point(17, 38);
            this.txtDUE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDUE.Name = "txtDUE";
            this.txtDUE.Size = new System.Drawing.Size(193, 22);
            this.txtDUE.TabIndex = 22;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 20);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 21;
            this.label2.Text = "Nr. DUE";
            // 
            // pnlTotalDUE
            // 
            this.pnlTotalDUE.Controls.Add(this.lblWebHooks);
            this.pnlTotalDUE.Controls.Add(this.progressWebHooks);
            this.pnlTotalDUE.Controls.Add(this.lblDeadLineLPCO);
            this.pnlTotalDUE.Controls.Add(this.pgrDeadLineDia);
            this.pnlTotalDUE.Controls.Add(this.lblAverbado);
            this.pnlTotalDUE.Controls.Add(this.progressBar3);
            this.pnlTotalDUE.Controls.Add(this.label4);
            this.pnlTotalDUE.Controls.Add(this.progressBar2);
            this.pnlTotalDUE.Controls.Add(this.label3);
            this.pnlTotalDUE.Controls.Add(this.progressBar1);
            this.pnlTotalDUE.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlTotalDUE.Location = new System.Drawing.Point(444, 0);
            this.pnlTotalDUE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTotalDUE.Name = "pnlTotalDUE";
            this.pnlTotalDUE.Size = new System.Drawing.Size(493, 284);
            this.pnlTotalDUE.TabIndex = 19;
            // 
            // lblWebHooks
            // 
            this.lblWebHooks.AutoSize = true;
            this.lblWebHooks.Location = new System.Drawing.Point(0, 224);
            this.lblWebHooks.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWebHooks.Name = "lblWebHooks";
            this.lblWebHooks.Size = new System.Drawing.Size(146, 16);
            this.lblWebHooks.TabIndex = 31;
            this.lblWebHooks.Text = "Atualização Webhooks";
            // 
            // progressWebHooks
            // 
            this.progressWebHooks.Location = new System.Drawing.Point(4, 244);
            this.progressWebHooks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progressWebHooks.Name = "progressWebHooks";
            this.progressWebHooks.Size = new System.Drawing.Size(472, 28);
            this.progressWebHooks.TabIndex = 30;
            // 
            // lblDeadLineLPCO
            // 
            this.lblDeadLineLPCO.AutoSize = true;
            this.lblDeadLineLPCO.Location = new System.Drawing.Point(0, 174);
            this.lblDeadLineLPCO.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDeadLineLPCO.Name = "lblDeadLineLPCO";
            this.lblDeadLineLPCO.Size = new System.Drawing.Size(73, 16);
            this.lblDeadLineLPCO.TabIndex = 29;
            this.lblDeadLineLPCO.Text = "DeadLines";
            // 
            // pgrDeadLineDia
            // 
            this.pgrDeadLineDia.Location = new System.Drawing.Point(4, 193);
            this.pgrDeadLineDia.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pgrDeadLineDia.Name = "pgrDeadLineDia";
            this.pgrDeadLineDia.Size = new System.Drawing.Size(472, 28);
            this.pgrDeadLineDia.TabIndex = 28;
            // 
            // lblAverbado
            // 
            this.lblAverbado.AutoSize = true;
            this.lblAverbado.Location = new System.Drawing.Point(0, 119);
            this.lblAverbado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAverbado.Name = "lblAverbado";
            this.lblAverbado.Size = new System.Drawing.Size(73, 16);
            this.lblAverbado.TabIndex = 27;
            this.lblAverbado.Text = "DeadLines";
            // 
            // progressBar3
            // 
            this.progressBar3.Location = new System.Drawing.Point(4, 139);
            this.progressBar3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progressBar3.Name = "progressBar3";
            this.progressBar3.Size = new System.Drawing.Size(472, 28);
            this.progressBar3.TabIndex = 26;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(0, 65);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 16);
            this.label4.TabIndex = 25;
            this.label4.Text = "DeadLines";
            // 
            // progressBar2
            // 
            this.progressBar2.Location = new System.Drawing.Point(4, 85);
            this.progressBar2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progressBar2.Name = "progressBar2";
            this.progressBar2.Size = new System.Drawing.Size(472, 28);
            this.progressBar2.TabIndex = 24;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(0, 1);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 16);
            this.label3.TabIndex = 23;
            this.label3.Text = "DeadLines";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(4, 21);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(472, 28);
            this.progressBar1.TabIndex = 22;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panel3);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage2.Size = new System.Drawing.Size(945, 328);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "LPCO";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(4, 4);
            this.panel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(937, 143);
            this.panel3.TabIndex = 7;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblLPCOTodos);
            this.panel4.Controls.Add(this.pgrDeadLineTodos);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel4.Location = new System.Drawing.Point(441, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(496, 143);
            this.panel4.TabIndex = 19;
            // 
            // lblLPCOTodos
            // 
            this.lblLPCOTodos.AutoSize = true;
            this.lblLPCOTodos.Location = new System.Drawing.Point(13, 74);
            this.lblLPCOTodos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLPCOTodos.Name = "lblLPCOTodos";
            this.lblLPCOTodos.Size = new System.Drawing.Size(73, 16);
            this.lblLPCOTodos.TabIndex = 25;
            this.lblLPCOTodos.Text = "DeadLines";
            // 
            // pgrDeadLineTodos
            // 
            this.pgrDeadLineTodos.Location = new System.Drawing.Point(17, 94);
            this.pgrDeadLineTodos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pgrDeadLineTodos.Name = "pgrDeadLineTodos";
            this.pgrDeadLineTodos.Size = new System.Drawing.Size(472, 28);
            this.pgrDeadLineTodos.TabIndex = 24;
            // 
            // tmrAverbado
            // 
            this.tmrAverbado.Interval = 3000;
            this.tmrAverbado.Tick += new System.EventHandler(this.tmrAverbado_Tick);
            // 
            // tmrLPCO
            // 
            this.tmrLPCO.Enabled = true;
            this.tmrLPCO.Interval = 3000;
            this.tmrLPCO.Tick += new System.EventHandler(this.tmrLPCO_Tick);
            // 
            // tmrWebHooks
            // 
            this.tmrWebHooks.Enabled = true;
            this.tmrWebHooks.Interval = 3000;
            this.tmrWebHooks.Tick += new System.EventHandler(this.tmrWebHooks_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(953, 386);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Consulta Situação DUE";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgLpco)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDUE)).EndInit();
            this.panel1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.pnlTotalDUE.ResumeLayout(false);
            this.pnlTotalDUE.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem abrirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Timer tmrDUE;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pararConsultaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iniciarConsultaToolStripMenuItem;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlTotalDUE;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStatus;
        private System.Windows.Forms.ToolStripProgressBar progresso;
        private System.Windows.Forms.ToolStripStatusLabel statusTempo;
        private System.Windows.Forms.DataGridView dgDUE;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ProgressBar progressBar2;
        private System.Windows.Forms.Label lblAverbado;
        private System.Windows.Forms.ProgressBar progressBar3;
        private System.Windows.Forms.Timer tmrAverbado;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblLPCOTodos;
        private System.Windows.Forms.ProgressBar pgrDeadLineTodos;
        private System.Windows.Forms.Timer tmrLPCO;
        private System.Windows.Forms.DataGridView dgLpco;
        private System.Windows.Forms.Label lblDeadLineLPCO;
        private System.Windows.Forms.ProgressBar pgrDeadLineDia;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnConsultarDeadLineLPCO;
        private System.Windows.Forms.Button btnConsultarLPCO;
        private System.Windows.Forms.Button btnListarLPCO;
        private System.Windows.Forms.TextBox txtLpco;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnConsultarSD;
        private System.Windows.Forms.TextBox txtRUC;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDUE;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripStatusLabel lblConsultas;
        private System.Windows.Forms.ToolStripStatusLabel lblUltimaConsulta;
        private System.Windows.Forms.Label lblWebHooks;
        private System.Windows.Forms.ProgressBar progressWebHooks;
        private System.Windows.Forms.Timer tmrWebHooks;
        private System.Windows.Forms.Timer tmrLPCOManual;
        private System.Windows.Forms.ToolStripMenuItem testarEnvioMinervaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem enviarTesteLPCOToolStripMenuItem;
    }
}

