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
            this.lblTratamento = new System.Windows.Forms.Label();
            this.pgbTributos = new System.Windows.Forms.ProgressBar();
            this.button3 = new System.Windows.Forms.Button();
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
            this.lblDiagnosticoDUIMP = new System.Windows.Forms.Label();
            this.pgDiagnosticoDUIMP = new System.Windows.Forms.ProgressBar();
            this.lblConsultACS = new System.Windows.Forms.Label();
            this.progressBarACS = new System.Windows.Forms.ProgressBar();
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
            this.tmrACS = new System.Windows.Forms.Timer(this.components);
            this.tmrDiagnosticoDUIMP = new System.Windows.Forms.Timer(this.components);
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
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.abrirToolStripMenuItem,
            this.sairToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(101, 48);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // abrirToolStripMenuItem
            // 
            this.abrirToolStripMenuItem.Name = "abrirToolStripMenuItem";
            this.abrirToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
            this.abrirToolStripMenuItem.Text = "Abrir";
            this.abrirToolStripMenuItem.Click += new System.EventHandler(this.abrirToolStripMenuItem_Click);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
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
            // tmrDUE
            // 
            this.tmrDUE.Interval = 1000;
            this.tmrDUE.Tick += new System.EventHandler(this.tmrDUE_Tick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 1, 0, 1);
            this.menuStrip1.Size = new System.Drawing.Size(715, 24);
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
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(50, 22);
            this.menuToolStripMenuItem.Text = "Menu";
            // 
            // pararConsultaToolStripMenuItem
            // 
            this.pararConsultaToolStripMenuItem.Name = "pararConsultaToolStripMenuItem";
            this.pararConsultaToolStripMenuItem.Size = new System.Drawing.Size(181, 22);
            this.pararConsultaToolStripMenuItem.Text = "Parar Consulta";
            this.pararConsultaToolStripMenuItem.Click += new System.EventHandler(this.pararConsultaToolStripMenuItem_Click);
            // 
            // iniciarConsultaToolStripMenuItem
            // 
            this.iniciarConsultaToolStripMenuItem.Name = "iniciarConsultaToolStripMenuItem";
            this.iniciarConsultaToolStripMenuItem.Size = new System.Drawing.Size(181, 22);
            this.iniciarConsultaToolStripMenuItem.Text = "Iniciar Consulta";
            this.iniciarConsultaToolStripMenuItem.Click += new System.EventHandler(this.iniciarConsultaToolStripMenuItem_Click);
            // 
            // testarEnvioMinervaToolStripMenuItem
            // 
            this.testarEnvioMinervaToolStripMenuItem.Name = "testarEnvioMinervaToolStripMenuItem";
            this.testarEnvioMinervaToolStripMenuItem.Size = new System.Drawing.Size(181, 22);
            this.testarEnvioMinervaToolStripMenuItem.Text = "testar envio minerva";
            this.testarEnvioMinervaToolStripMenuItem.Click += new System.EventHandler(this.testarEnvioMinervaToolStripMenuItem_Click);
            // 
            // enviarTesteLPCOToolStripMenuItem
            // 
            this.enviarTesteLPCOToolStripMenuItem.Name = "enviarTesteLPCOToolStripMenuItem";
            this.enviarTesteLPCOToolStripMenuItem.Size = new System.Drawing.Size(181, 22);
            this.enviarTesteLPCOToolStripMenuItem.Text = "Enviar Teste LPCO";
            this.enviarTesteLPCOToolStripMenuItem.Click += new System.EventHandler(this.enviarTesteLPCOToolStripMenuItem_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 24);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(715, 364);
            this.tabControl1.TabIndex = 3;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(707, 338);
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
            this.panel2.Location = new System.Drawing.Point(3, 313);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(701, 22);
            this.panel2.TabIndex = 6;
            // 
            // dgLpco
            // 
            this.dgLpco.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgLpco.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgLpco.Location = new System.Drawing.Point(0, -136);
            this.dgLpco.Name = "dgLpco";
            this.dgLpco.RowHeadersWidth = 62;
            this.dgLpco.Size = new System.Drawing.Size(701, 128);
            this.dgLpco.TabIndex = 7;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStatus,
            this.progresso,
            this.statusTempo,
            this.lblConsultas,
            this.lblUltimaConsulta});
            this.statusStrip1.Location = new System.Drawing.Point(0, -8);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(701, 30);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStatus
            // 
            this.toolStatus.Name = "toolStatus";
            this.toolStatus.Size = new System.Drawing.Size(93, 25);
            this.toolStatus.Text = "Consulta parada";
            // 
            // progresso
            // 
            this.progresso.Name = "progresso";
            this.progresso.Size = new System.Drawing.Size(300, 24);
            // 
            // statusTempo
            // 
            this.statusTempo.Name = "statusTempo";
            this.statusTempo.Size = new System.Drawing.Size(44, 25);
            this.statusTempo.Text = "Tempo";
            // 
            // lblConsultas
            // 
            this.lblConsultas.Name = "lblConsultas";
            this.lblConsultas.Size = new System.Drawing.Size(59, 25);
            this.lblConsultas.Text = "Consultas";
            // 
            // lblUltimaConsulta
            // 
            this.lblUltimaConsulta.Name = "lblUltimaConsulta";
            this.lblUltimaConsulta.Size = new System.Drawing.Size(121, 25);
            this.lblUltimaConsulta.Text = "Log última consulta...";
            // 
            // dgDUE
            // 
            this.dgDUE.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDUE.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgDUE.Location = new System.Drawing.Point(0, 0);
            this.dgDUE.Name = "dgDUE";
            this.dgDUE.RowHeadersWidth = 62;
            this.dgDUE.Size = new System.Drawing.Size(701, 22);
            this.dgDUE.TabIndex = 5;
            this.dgDUE.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgDUE_RowPrePaint);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblTratamento);
            this.panel1.Controls.Add(this.pgbTributos);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.pnlTotalDUE);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(701, 310);
            this.panel1.TabIndex = 5;
            // 
            // lblTratamento
            // 
            this.lblTratamento.AutoSize = true;
            this.lblTratamento.Location = new System.Drawing.Point(3, 265);
            this.lblTratamento.Name = "lblTratamento";
            this.lblTratamento.Size = new System.Drawing.Size(117, 13);
            this.lblTratamento.TabIndex = 34;
            this.lblTratamento.Text = "Atualização Webhooks";
            // 
            // pgbTributos
            // 
            this.pgbTributos.Location = new System.Drawing.Point(6, 281);
            this.pgbTributos.Name = "pgbTributos";
            this.pgbTributos.Size = new System.Drawing.Size(305, 23);
            this.pgbTributos.TabIndex = 33;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(60, 216);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(196, 39);
            this.button3.TabIndex = 31;
            this.button3.Text = "Importa Tratamento Tributário";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnConsultarDeadLineLPCO);
            this.groupBox2.Controls.Add(this.btnConsultarLPCO);
            this.groupBox2.Controls.Add(this.btnListarLPCO);
            this.groupBox2.Controls.Add(this.txtLpco);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Location = new System.Drawing.Point(6, 114);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(319, 96);
            this.groupBox2.TabIndex = 28;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "LPCO";
            // 
            // btnConsultarDeadLineLPCO
            // 
            this.btnConsultarDeadLineLPCO.Location = new System.Drawing.Point(164, 41);
            this.btnConsultarDeadLineLPCO.Name = "btnConsultarDeadLineLPCO";
            this.btnConsultarDeadLineLPCO.Size = new System.Drawing.Size(141, 23);
            this.btnConsultarDeadLineLPCO.TabIndex = 31;
            this.btnConsultarDeadLineLPCO.Text = "Consultar DUE DeadLine";
            this.btnConsultarDeadLineLPCO.UseVisualStyleBackColor = true;
            this.btnConsultarDeadLineLPCO.Visible = false;
            this.btnConsultarDeadLineLPCO.Click += new System.EventHandler(this.btnConsultarDeadLineLPCO_Click);
            // 
            // btnConsultarLPCO
            // 
            this.btnConsultarLPCO.Location = new System.Drawing.Point(164, 70);
            this.btnConsultarLPCO.Name = "btnConsultarLPCO";
            this.btnConsultarLPCO.Size = new System.Drawing.Size(141, 23);
            this.btnConsultarLPCO.TabIndex = 30;
            this.btnConsultarLPCO.Text = "Consultar LPCO";
            this.btnConsultarLPCO.UseVisualStyleBackColor = true;
            this.btnConsultarLPCO.Click += new System.EventHandler(this.btnConsultarLPCO_Click_1);
            // 
            // btnListarLPCO
            // 
            this.btnListarLPCO.Location = new System.Drawing.Point(164, 12);
            this.btnListarLPCO.Name = "btnListarLPCO";
            this.btnListarLPCO.Size = new System.Drawing.Size(141, 23);
            this.btnListarLPCO.TabIndex = 29;
            this.btnListarLPCO.Text = "Listar";
            this.btnListarLPCO.UseVisualStyleBackColor = true;
            this.btnListarLPCO.Click += new System.EventHandler(this.btnListarLPCO_Click);
            // 
            // txtLpco
            // 
            this.txtLpco.Location = new System.Drawing.Point(12, 32);
            this.txtLpco.Name = "txtLpco";
            this.txtLpco.Size = new System.Drawing.Size(146, 20);
            this.txtLpco.TabIndex = 28;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(9, 17);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 13);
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
            this.groupBox1.Location = new System.Drawing.Point(5, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(320, 100);
            this.groupBox1.TabIndex = 27;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DUE";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(165, 40);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(141, 23);
            this.button2.TabIndex = 27;
            this.button2.Text = "Consultar DUE DeadLine";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Visible = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(165, 68);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(141, 23);
            this.button1.TabIndex = 26;
            this.button1.Text = "Consultar DUE";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnConsultarSD_Click);
            // 
            // btnConsultarSD
            // 
            this.btnConsultarSD.Location = new System.Drawing.Point(165, 13);
            this.btnConsultarSD.Name = "btnConsultarSD";
            this.btnConsultarSD.Size = new System.Drawing.Size(141, 23);
            this.btnConsultarSD.TabIndex = 25;
            this.btnConsultarSD.Text = "Listar";
            this.btnConsultarSD.UseVisualStyleBackColor = true;
            this.btnConsultarSD.Click += new System.EventHandler(this.btnConsultarSD_Click_1);
            // 
            // txtRUC
            // 
            this.txtRUC.Location = new System.Drawing.Point(13, 68);
            this.txtRUC.Name = "txtRUC";
            this.txtRUC.Size = new System.Drawing.Size(146, 20);
            this.txtRUC.TabIndex = 24;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 23;
            this.label1.Text = "Nr. RUC";
            // 
            // txtDUE
            // 
            this.txtDUE.Location = new System.Drawing.Point(13, 31);
            this.txtDUE.Name = "txtDUE";
            this.txtDUE.Size = new System.Drawing.Size(146, 20);
            this.txtDUE.TabIndex = 22;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 21;
            this.label2.Text = "Nr. DUE";
            // 
            // pnlTotalDUE
            // 
            this.pnlTotalDUE.Controls.Add(this.lblDiagnosticoDUIMP);
            this.pnlTotalDUE.Controls.Add(this.pgDiagnosticoDUIMP);
            this.pnlTotalDUE.Controls.Add(this.lblConsultACS);
            this.pnlTotalDUE.Controls.Add(this.progressBarACS);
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
            this.pnlTotalDUE.Location = new System.Drawing.Point(331, 0);
            this.pnlTotalDUE.Name = "pnlTotalDUE";
            this.pnlTotalDUE.Size = new System.Drawing.Size(370, 310);
            this.pnlTotalDUE.TabIndex = 19;
            this.pnlTotalDUE.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTotalDUE_Paint);
            // 
            // lblDiagnosticoDUIMP
            // 
            this.lblDiagnosticoDUIMP.AutoSize = true;
            this.lblDiagnosticoDUIMP.Location = new System.Drawing.Point(3, 266);
            this.lblDiagnosticoDUIMP.Name = "lblDiagnosticoDUIMP";
            this.lblDiagnosticoDUIMP.Size = new System.Drawing.Size(220, 13);
            this.lblDiagnosticoDUIMP.TabIndex = 36;
            this.lblDiagnosticoDUIMP.Text = "Atualização Webhooks - Diagnóstico DUIMP";
            // 
            // pgDiagnosticoDUIMP
            // 
            this.pgDiagnosticoDUIMP.Location = new System.Drawing.Point(3, 282);
            this.pgDiagnosticoDUIMP.Name = "pgDiagnosticoDUIMP";
            this.pgDiagnosticoDUIMP.Size = new System.Drawing.Size(354, 23);
            this.pgDiagnosticoDUIMP.TabIndex = 35;
            // 
            // lblConsultACS
            // 
            this.lblConsultACS.AutoSize = true;
            this.lblConsultACS.Location = new System.Drawing.Point(3, 224);
            this.lblConsultACS.Name = "lblConsultACS";
            this.lblConsultACS.Size = new System.Drawing.Size(130, 13);
            this.lblConsultACS.TabIndex = 34;
            this.lblConsultACS.Text = "Consulta Certificados ACS";
            // 
            // progressBarACS
            // 
            this.progressBarACS.Location = new System.Drawing.Point(3, 240);
            this.progressBarACS.Name = "progressBarACS";
            this.progressBarACS.Size = new System.Drawing.Size(354, 23);
            this.progressBarACS.TabIndex = 32;
            // 
            // lblWebHooks
            // 
            this.lblWebHooks.AutoSize = true;
            this.lblWebHooks.Location = new System.Drawing.Point(0, 182);
            this.lblWebHooks.Name = "lblWebHooks";
            this.lblWebHooks.Size = new System.Drawing.Size(117, 13);
            this.lblWebHooks.TabIndex = 31;
            this.lblWebHooks.Text = "Atualização Webhooks";
            // 
            // progressWebHooks
            // 
            this.progressWebHooks.Location = new System.Drawing.Point(3, 198);
            this.progressWebHooks.Name = "progressWebHooks";
            this.progressWebHooks.Size = new System.Drawing.Size(354, 23);
            this.progressWebHooks.TabIndex = 30;
            // 
            // lblDeadLineLPCO
            // 
            this.lblDeadLineLPCO.AutoSize = true;
            this.lblDeadLineLPCO.Location = new System.Drawing.Point(0, 141);
            this.lblDeadLineLPCO.Name = "lblDeadLineLPCO";
            this.lblDeadLineLPCO.Size = new System.Drawing.Size(58, 13);
            this.lblDeadLineLPCO.TabIndex = 29;
            this.lblDeadLineLPCO.Text = "DeadLines";
            // 
            // pgrDeadLineDia
            // 
            this.pgrDeadLineDia.Location = new System.Drawing.Point(3, 157);
            this.pgrDeadLineDia.Name = "pgrDeadLineDia";
            this.pgrDeadLineDia.Size = new System.Drawing.Size(354, 23);
            this.pgrDeadLineDia.TabIndex = 28;
            // 
            // lblAverbado
            // 
            this.lblAverbado.AutoSize = true;
            this.lblAverbado.Location = new System.Drawing.Point(0, 97);
            this.lblAverbado.Name = "lblAverbado";
            this.lblAverbado.Size = new System.Drawing.Size(58, 13);
            this.lblAverbado.TabIndex = 27;
            this.lblAverbado.Text = "DeadLines";
            // 
            // progressBar3
            // 
            this.progressBar3.Location = new System.Drawing.Point(3, 113);
            this.progressBar3.Name = "progressBar3";
            this.progressBar3.Size = new System.Drawing.Size(354, 23);
            this.progressBar3.TabIndex = 26;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(0, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 13);
            this.label4.TabIndex = 25;
            this.label4.Text = "DeadLines";
            // 
            // progressBar2
            // 
            this.progressBar2.Location = new System.Drawing.Point(3, 69);
            this.progressBar2.Name = "progressBar2";
            this.progressBar2.Size = new System.Drawing.Size(354, 23);
            this.progressBar2.TabIndex = 24;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(0, 1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 13);
            this.label3.TabIndex = 23;
            this.label3.Text = "DeadLines";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(3, 17);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(354, 23);
            this.progressBar1.TabIndex = 22;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panel3);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(707, 338);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "LPCO";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(701, 116);
            this.panel3.TabIndex = 7;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblLPCOTodos);
            this.panel4.Controls.Add(this.pgrDeadLineTodos);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel4.Location = new System.Drawing.Point(329, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(372, 116);
            this.panel4.TabIndex = 19;
            // 
            // lblLPCOTodos
            // 
            this.lblLPCOTodos.AutoSize = true;
            this.lblLPCOTodos.Location = new System.Drawing.Point(10, 60);
            this.lblLPCOTodos.Name = "lblLPCOTodos";
            this.lblLPCOTodos.Size = new System.Drawing.Size(58, 13);
            this.lblLPCOTodos.TabIndex = 25;
            this.lblLPCOTodos.Text = "DeadLines";
            // 
            // pgrDeadLineTodos
            // 
            this.pgrDeadLineTodos.Location = new System.Drawing.Point(13, 76);
            this.pgrDeadLineTodos.Name = "pgrDeadLineTodos";
            this.pgrDeadLineTodos.Size = new System.Drawing.Size(354, 23);
            this.pgrDeadLineTodos.TabIndex = 24;
            // 
            // tmrAverbado
            // 
            this.tmrAverbado.Enabled = true;
            this.tmrAverbado.Interval = 14400000;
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
            // tmrLPCOManual
            // 
            this.tmrLPCOManual.Interval = 180000;
            this.tmrLPCOManual.Tick += new System.EventHandler(this.tmrLPCOManual_Tick);
            // 
            // tmrACS
            // 
            this.tmrACS.Enabled = true;
            this.tmrACS.Interval = 180000;
            this.tmrACS.Tick += new System.EventHandler(this.tmrACS_Tick);
            // 
            // tmrDiagnosticoDUIMP
            // 
            this.tmrDiagnosticoDUIMP.Interval = 3000;
            this.tmrDiagnosticoDUIMP.Tick += new System.EventHandler(this.tmrDiagnosticoDUIMP_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(715, 388);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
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
            this.panel1.PerformLayout();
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
        private System.Windows.Forms.Timer tmrLPCOManual;
        private System.Windows.Forms.ToolStripMenuItem testarEnvioMinervaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem enviarTesteLPCOToolStripMenuItem;
        private System.Windows.Forms.Timer tmrACS;
        private System.Windows.Forms.Label lblConsultACS;
        private System.Windows.Forms.ProgressBar progressBarACS;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ProgressBar pgbTributos;
        private System.Windows.Forms.Label lblTratamento;
        private System.Windows.Forms.Timer tmrDiagnosticoDUIMP;
        private System.Windows.Forms.Label lblDiagnosticoDUIMP;
        private System.Windows.Forms.ProgressBar pgDiagnosticoDUIMP;
        private System.Windows.Forms.Timer tmrWebHooks;
    }
}

