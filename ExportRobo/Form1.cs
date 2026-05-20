using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ExportRobo.Model;
using RestSharp;
using static ExportRobo.Model.Geral;
using Microsoft.VisualBasic;


namespace ExportRobo
{
    public partial class Form1 : Form
    {
        private int iTempo;
        private Thread trd;
        
        static Boolean bACS = true;
        static Boolean bAverbado = false;
        static Boolean bWebHooks = false;
        static Boolean bDeadLine = false;
        static Boolean bLPCO = false;
        static Boolean bLPCO2 = false;
        static Boolean bDiagnostico = true;

       


        static int contadord = 1;
        static int contador = 1;
        DateTime diaAtual = DateTime.Now.Date;
        static string strAux = "";
        static string strAux2 = "";
        static int contadorGeral = 0;
        DateTime dtInicio = DateTime.Now;
        Geral geral = new Geral();
        public IRestResponse<ExportRobo.Model.PortalUnicoSiscomex.RetornoAutenticacao> Autentica = null;

        public Form1()
        {
            InitializeComponent();

            //tarefaWebHooksDiagnosticoDUImp();

            tmrACS_Tick(null, null);


            /*
             * 
             * descomentar somente para testar
            tmrACS.Enabled = false;
            tmrAverbado.Enabled = false;
            tmrDUE.Enabled = false;
            tmrLPCO.Enabled = false;
            tmrDiagnosticoDUIMP.Enabled = false;

            tarefaWebHooksDiagnosticoDUImp();
            */
           
        }



        private void CalculaTempoQtd()
        {
            contadorGeral++;
            TimeSpan Tempo = dtInicio.Subtract(DateTime.Now);
            int hora = Tempo.Hours;
            int min = Tempo.Minutes;
            int sec = Tempo.Seconds;
            string shr = "", smin = "", ssec = "";
            if (hora < 0) hora = hora * -1;
            if (min < 0) min = min * -1;
            if (sec < 0) sec = sec * -1;

            if (hora < 10) shr = "0" + hora.ToString(); else shr = hora.ToString();
            if (min < 10) smin = "0" + min.ToString(); else smin = min.ToString();
            if (sec < 10) ssec = "0" + sec.ToString(); else ssec = sec.ToString();

            string sTempo = shr + ":" + smin + ":" + ssec;

            lblConsultas.Text = "Total Consultado: " + contadorGeral.ToString() + " em: " + sTempo;
            //SetControlPropertyValue(lblConsultas, "text", "Total Consultado: " + contadorGeral.ToString());
            if (hora == 1)
            {
                lblUltimaConsulta.Text = "Quantidade última hora " + String.Format("{0:HH:mm:ss}", DateTime.Now) + ": " + contadorGeral.ToString();
                dtInicio = DateTime.Now;
                contadorGeral = 0;
            }

        }
        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Show();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            System.Environment.Exit(1);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            //ConsultarLPCO();


            //btnConsultarSD_Click(sender, e);
            //button2_Click(sender, e);

            //btnListarLPCO_Click(sender, e);
            //btnConsultarLPCO_Click(sender, e);

        }

        private void btnConsultarSD_Click(object sender, EventArgs e)
        {

            //   txtDUE.Text = "20BR0000947642";

            DUE due = new DUE();
            //txtDUE.Text = "19BR0017446642";
            if (geral.linha == 0)
            {
                List<DUE.camposDUEPesquisa> lista = due.retornaDUEConsulta(txtDUE.Text, txtRUC.Text);
                //lblTotalDUE.Text = lista.Count.ToString()+"   ";
                dgDUE.DataSource = lista;

                dgDUE.Columns[0].HeaderText = "Dt. Processo";
                dgDUE.Columns[1].HeaderText = "Nr. Processo";
                dgDUE.Columns[2].HeaderText = "Dt. Registro";
                dgDUE.Columns[3].HeaderText = "Dt. Dead Line";
                dgDUE.Columns[4].HeaderText = "Nr. DUE";
                dgDUE.Columns[5].HeaderText = "Nr. RUC";
                dgDUE.Columns[6].HeaderText = "Usuário Registro";
                dgDUE.Columns[7].HeaderText = "Data Desembaraço";
                dgDUE.Columns[8].HeaderText = "Cód. Situação";
                dgDUE.Columns[9].HeaderText = "Situação";
                dgDUE.Columns[10].HeaderText = "Bloqueio";
                dgDUE.Columns[11].HeaderText = "Controle ADM.";
                dgDUE.Columns[12].HeaderText = "Terminal Redex";
                dgDUE.Columns[13].HeaderText = "Env. Redex";
                dgDUE.Columns[14].HeaderText = "Terminal Embarque";
                dgDUE.Columns[15].HeaderText = "Env. Embarque";


                dgDUE.Columns[1].Width = 140;
                dgDUE.Columns[2].Width = 140;
                dgDUE.Columns[3].Width = 120;
                dgDUE.Columns[4].Width = 120;
                dgDUE.Columns[5].Width = 120;
                dgDUE.Columns[6].Width = 120;
                dgDUE.Columns[7].Width = 120;
                dgDUE.Columns[8].Width = 120;
                dgDUE.Columns[9].Width = 120;
                dgDUE.Columns[10].Width = 120;
                dgDUE.Columns[11].Width = 120;
                dgDUE.Columns[12].Width = 120;
                dgDUE.Columns[13].Width = 120;
                dgDUE.Columns[14].Width = 120;
                dgDUE.Columns[15].Width = 120;
                dgDUE.Columns[16].Visible = false;
                dgDUE.Columns[17].Visible = false;
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {




            if (sender.ToString() == "System.Windows.Forms.Button, Text: Consultar DUE")
            {
                iTempo = 0;
                tmrDUE.Enabled = false;
                bDeadLine = true;
            }
            PortalUnicoSiscomex portal = new PortalUnicoSiscomex();
            ConsultarPortal consulta = new ConsultarPortal();
            int total = dgDUE.Rows.Count;
            progressBar2.Value = geral.linha;
            progressBar2.Maximum = total;
            progressBar2.Minimum = 0;




            label4.Text = "Consultando DUE MANUALMENTE: (" + contadord.ToString() + ") (" + progressBar2.Value.ToString() + " de " + total.ToString() + ")";
            bool bErroConsulta = false;
            foreach (DataGridViewRow item in dgDUE.Rows)
            {
                if (bDeadLine == false)
                    break;
                if (item.Index >= geral.linha)
                {
                    if (geral.retornaDataConsultaDUE())
                    {
                        label4.Text = "Consultando DUE MANUALMENTE: (" + contadord.ToString() + ") " + item.Cells[4].Value.ToString() + " (" + progressBar2.Value.ToString() + " de " + total.ToString() + ")";

                        if (int.Parse(item.Cells[17].Value.ToString()) == 1)
                        {
                            string nrDUE = item.Cells[4].Value.ToString();
                            string[] aDUE = nrDUE.Split('\n');
                            for (int x = 0; x < aDUE.Length; x++)
                            {

                                if (!consulta.RealizarConsulta(aDUE[x], int.Parse(item.Cells[16].Value.ToString()), int.Parse(item.Cells[17].Value.ToString()), Autentica))
                                {
                                    CalculaTempoQtd();
                                    //break;
                                }
                                CalculaTempoQtd();


                            }
                        }
                        else
                        {
                            if (!consulta.RealizarConsulta(item.Cells[4].Value.ToString(), int.Parse(item.Cells[16].Value.ToString()), int.Parse(item.Cells[17].Value.ToString()), Autentica))
                            {
                                CalculaTempoQtd();
                                //break;
                            }
                        }
                        CalculaTempoQtd();
                        //lblConsultas.Text = "Total Consultado: " + contadorGeral.ToString();
                        progressBar2.Value = progressBar2.Value + 1;

                        for (int n = 1; n <= 4; n++)
                        {
                            Thread.Sleep(500);
                            Application.DoEvents();
                        }


                        CalculaTempoQtd();
                        if (sender.ToString() == "System.Windows.Forms.Button, Text: Consultar DUE")
                        {
                            tmrDUE.Enabled = true;
                        }
                    }
                    else
                    {
                        bErroConsulta = true;
                        //geral.linha = item.Index;
                        break;
                    }
                    geral.linha = item.Index;
                }
            }
            if (!bErroConsulta)
                geral.linha = 0;

        }

        private void dgDUE_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (dgDUE.Rows[e.RowIndex].Cells[8].Value.ToString() == "40" && dgDUE.Rows[e.RowIndex].Cells[10].Value.ToString() == "2")
            {
                dgDUE.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Green;
            }

            if (dgDUE.Rows[e.RowIndex].Cells[8].Value.ToString() == "40" && dgDUE.Rows[e.RowIndex].Cells[10].Value.ToString() == "1")
            {
                dgDUE.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Purple;
            }

            if (dgDUE.Rows[e.RowIndex].Cells[8].Value.ToString() == "10")
            {
                dgDUE.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Gray;
            }

            if (dgDUE.Rows[e.RowIndex].Cells[8].Value.ToString() == "21")
            {
                dgDUE.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
            }

            if (dgDUE.Rows[e.RowIndex].Cells[8].Value.ToString() == "30")
            {
                dgDUE.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Pink;
            }
        }

        private void tmrDUE_Tick(object sender, EventArgs e)
        {


            //if (iTempo >= Geral.iTempo)
            {
                if (diaAtual != DateTime.Now.Date)
                {
                    contador = 1;
                    diaAtual = DateTime.Now.Date;
                }


                tmrDUE.Enabled = false;
                btnConsultarSD_Click(sender, e);
                button1_Click(sender, e);

                tmrDUE.Enabled = true;



                iTempo = 0;
            }

            statusTempo.Text = "próxima consulta em " + iTempo.ToString() + " de " + Geral.iTempo.ToString();
            iTempo++;
            Application.DoEvents();


        }

        private void pararConsultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tmrDUE.Enabled = false;
            bDeadLine = false;
        }

        private void iniciarConsultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tmrDUE.Enabled = true;
            bDeadLine = true;
            button2_Click(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Thread trd = new Thread(new ThreadStart(this.Tarefa));
            trd.IsBackground = true;
            trd.Start();
        }

        private void Tarefa()
        {
            PortalUnicoSiscomex portal = new PortalUnicoSiscomex();
            try
            {
                while (bDeadLine)
                {
                    Thread.Sleep(180000);
                    /*
                    if (Autentica == null)
                    {
                        portal.Autenticar();
                        if (portal.Autenticacao != null)
                        {
                            Autentica = portal.Autenticacao;
                        }
                    }
                     */
                    Geral geral = new Geral();


                    if (geral.retornaDataConsultaDUE())
                    {
                        DUE due = new DUE();
                        ConsultarPortal consulta = new ConsultarPortal();
                        List<DUE.camposDUEPesquisa> lista = due.retornaDUEConsultaDeadLine();
                        int total = lista.Count;
                        int n = 0;
                        SetControlPropertyValue(progressBar1, "value", n);
                        SetControlPropertyValue(progressBar1, "Maximum", total);
                        SetControlPropertyValue(progressBar1, "Minimum", 0);
                        //progressBar1.Maximum = total;
                        //progressBar1.Minimum = 0;


                        string str = "";
                        foreach (var conteudo in lista)
                        {
                            if (bDeadLine == false)
                                break;
                            //label3.Text = "Consultando por Deadline: " + conteudo.NR_DUE + " (" + progresso.Value.ToString() + " de " + total.ToString() + ")";
                            str = "Consultando por Deadline(" + contador.ToString() + "): " + conteudo.NR_DUE + " (" + n.ToString() + " de " + total.ToString() + ")";
                            SetControlPropertyValue(label3, "text", str);
                            if (!consulta.RealizarConsulta(conteudo.NR_DUE, conteudo.CD_DUE, 0, Autentica))
                            {
                                SetControlPropertyValue(lblAverbado, "text", "ERRO AO CONSULTAR DUE: " + conteudo.NR_DUE);
                                break;
                            }
                            n = n + 1;
                            if (n <= progressBar1.Maximum)
                                SetControlPropertyValue(progressBar1, "value", n);

                            //Progresso2.Value = progresso.Value + 1;
                            Thread.Sleep(3000);
                            Application.DoEvents();
                        }
                        contador++;
                        CalculaTempoQtd();
                    }
                }
            }
            catch(Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "RealizarConsulta");
            }

        }

        private void Tarefa2()
        {
            try
            {

                DUE due = new DUE();
                ConsultarPortal consulta = new ConsultarPortal();
                List<DUE.camposDUEPesquisa> lista = due.retornaDUEConsultaAverbacao();
                int total = lista.Count;
                int n = 0;
                SetControlPropertyValue(progressBar3, "value", n);
                SetControlPropertyValue(progressBar3, "Maximum", total);
                SetControlPropertyValue(progressBar3, "Minimum", 0);
                //progressBar1.Maximum = total;
                //progressBar1.Minimum = 0;

                /*
                 * PortalUnicoSiscomex portal = new PortalUnicoSiscomex();

                if (Autentica == null)
                {
                    portal.Autenticar();
                    if (portal.Autenticacao != null)
                    {
                        Autentica = portal.Autenticacao;
                    }
                }
                 */
                //Envia e-mail informando que iniciou a consulta

                Email email = new Email();
                email.EnviaEmailAverbado("fabriciocardoso@sateldespachos.com.br;eduardo@sateldespachos.com.br", "Iniciado consulta averbado", "Início da consulta DUE averbadas: " + string.Format("{0:HH:mm}", DateTime.Now));
                string str = "";
                foreach (var conteudo in lista)
                {
                    if (bDeadLine == false)
                        break;
                    //label3.Text = "Consultando por Deadline: " + conteudo.NR_DUE + " (" + progresso.Value.ToString() + " de " + total.ToString() + ")";
                    str = "Consultando por Averbados: " + conteudo.NR_DUE + " (" + n.ToString() + " de " + total.ToString() + ")";
                    strAux = " (" + conteudo.NR_DUE + " (" + n.ToString() + " de " + total.ToString() + "))";
                    SetControlPropertyValue(lblAverbado, "text", str);
                    if (conteudo.IC_CONTIGENTE == 1)
                    {
                        string nrDUE = conteudo.NR_DUE;
                        string[] aDUE = nrDUE.Split('\n');
                        for (int x = 0; x < aDUE.Length; x++)
                        {
                            if (!consulta.RealizarConsulta(aDUE[x], conteudo.CD_DUE, conteudo.IC_CONTIGENTE, Autentica))
                            {
                                SetControlPropertyValue(lblAverbado, "text", "ERRO AO CONSULTAR DUE: " + aDUE[x]);
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (!consulta.RealizarConsulta(conteudo.NR_DUE, conteudo.CD_DUE, conteudo.IC_CONTIGENTE, Autentica))
                        {
                            SetControlPropertyValue(lblAverbado, "text", "ERRO AO CONSULTAR DUE: " + conteudo.NR_DUE);
                            break;
                        }
                    }
                    CalculaTempoQtd();
                    n = n + 1;
                    if (n <= progressBar3.Maximum)
                        SetControlPropertyValue(progressBar3, "value", n);
                    Thread.Sleep(3000);
                }
                bAverbado = true;
                SetControlPropertyValue(progressBar3, "value", 0);
                //enviar e-mail informando que acabou a consulta
                email.EnviaEmailAverbado("fabriciocardoso@sateldespachos.com.br;eduardo@sateldespachos.com.br", "Terminado consulta DUE averbada", "Termino consulta DUE averbadas: " + string.Format("{0:HH:mm}", DateTime.Now));
            }
            catch (Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "RealizarConsulta");
            }

        }
        delegate void SetControlValueCallback(Control oControl, string propName, object propValue);
        private void SetControlPropertyValue(Control oControl, string propName, object propValue)
        {
            if (oControl.InvokeRequired)
            {
                SetControlValueCallback d = new SetControlValueCallback(SetControlPropertyValue);
                oControl.Invoke(d, new object[] { oControl, propName, propValue });
            }
            else
            {
                Type t = oControl.GetType();
                PropertyInfo[] props = t.GetProperties();
                foreach (PropertyInfo p in props)
                {
                    if (p.Name.ToUpper() == propName.ToUpper())
                    {
                        p.SetValue(oControl, propValue, null);
                    }
                }
            }
        }

        private void TarefaWebHooks()
        {
            PortalUnicoSiscomex portal = new PortalUnicoSiscomex();

            try
            {
                DUE due = new DUE();
                ConsultarPortal consulta = new ConsultarPortal();
                List<DUE.camposDUEPesquisa> lista = due.retornaConsultaWebHooks();
                int total = lista.Count;
                int n = 0;
                SetControlPropertyValue(progressWebHooks, "value", n);
                SetControlPropertyValue(progressWebHooks, "Maximum", total);
                SetControlPropertyValue(progressWebHooks, "Minimum", 0);
                //progressBar1.Maximum = total;
                //progressBar1.Minimum = 0;


                string str = "";
                foreach (var conteudo in lista)
                {
                    n = n + 1;
                    str = "Consultando por PUSH: " + conteudo.NR_DUE + " (" + n.ToString() + " de " + total.ToString() + ")";
                    SetControlPropertyValue(lblWebHooks, "text", str);
                    ExportRobo.Model.DUE.RetornoSituacao retorno = new ExportRobo.Model.DUE.RetornoSituacao();

                    retorno = SimpleJson.DeserializeObject<ExportRobo.Model.DUE.RetornoSituacao>(conteudo.DS_INCOMING);
                    if (retorno != null)
                    {
                        if (!due.AlimentarRetornoAcompanhamentoDUE(conteudo.CD_DUE, retorno, conteudo.DS_INCOMING))
                        {
                            SetControlPropertyValue(lblWebHooks, "text", "ERRO AO CONSULTAR DUE: " + retorno.due.numero);
                            //break;
                        }
                    }
                    else
                    {
                        due.BaixaHistorico(conteudo.CD_HIST_DUE);
                    }

                    if (n <= progressWebHooks.Maximum)
                        SetControlPropertyValue(progressWebHooks, "value", n);

                    Application.DoEvents();
                }
                Thread.Sleep(10000);
                Application.DoEvents();
                bWebHooks = true;
            }
            catch(Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "RealizarConsulta");
                Thread.Sleep(10000);
                Application.DoEvents();
                bWebHooks = true;
            }
        }


        private void TarefaConsultaACS()
        {

            AssociacaoComercial acs = new AssociacaoComercial();

            List<AssociacaoComercial.CertificadoConsulta> lista = acs.ConsultasCertificadoACS();
            int total = lista.Count;
            int n = 0;
            SetControlPropertyValue(progressBarACS, "value", n);
            SetControlPropertyValue(progressBarACS, "Maximum", total);
            SetControlPropertyValue(progressBarACS, "Minimum", 0);

            string str = "";
            foreach (var conteudo in lista)
            {
                n = n + 1;
                str = "Consultando Status Certificados ACS: " + conteudo.cdCertificado + "( " + n.ToString() + " de " + total.ToString() + ")";
                SetControlPropertyValue(lblConsultACS, "text", str);
                Boolean retorno = false;

                retorno = acs.retornoACS(conteudo.cdCertificado, conteudo.protocolo_declaracao);

                if (retorno == false)
                {

                }

                if (n <= progressWebHooks.Maximum)
                    SetControlPropertyValue(progressBarACS, "value", n);
                Application.DoEvents();
            }


            str = "Última consulta Certificados: " + string.Format("{0:dd/MM/yyyy HH:mm:ss}", DateTime.Now);
            SetControlPropertyValue(lblConsultACS, "text", str);
            Thread.Sleep(10000);

            Thread.Sleep(10000);
            Application.DoEvents();
            bACS = true;



        }



        private void ConsultarLPCO()
        {

            try
            {
                //Thread.Sleep(Geral.iTempo * 1000);
                Geral geral = new Geral();
                if (geral.retornaDataConsultaDUE())

                {
                    Lpco lpco = new Lpco();
                    ConsultarPortal consulta = new ConsultarPortal();

                    string numeroLPCO = txtLpco.Text;

                    List<Lpco.camposLPCO> lista = lpco.retornaDadosLPCO(numeroLPCO);
                    int total = lista.Count;
                    int n = 0;
                    SetControlPropertyValue(progressBar1, "value", n);
                    SetControlPropertyValue(progressBar1, "Maximum", total);
                    SetControlPropertyValue(progressBar1, "Minimum", 0);
                    //progressBar1.Maximum = total;
                    //progressBar1.Minimum = 0;
                    /*
                    PortalUnicoSiscomex portal = new PortalUnicoSiscomex();
                    if (Autentica == null)
                    {
                        portal.Autenticar();
                        if (portal.Autenticacao != null)
                        {
                            Autentica = portal.Autenticacao;
                        }
                    }
                     */
                    string str = "";
                    foreach (var conteudo in lista)
                    {
                        if (bDeadLine == false)
                            break;

                        string sTexto = conteudo.nr_lpco;
                        if (!string.IsNullOrEmpty(sTexto))
                        {
                            sTexto = sTexto.Replace("\\n", "\n");
                        }

                        string[] sTextoAux = sTexto.Split('\n');

                        foreach (string itemLPCO in sTextoAux)
                        {
                            str = "Consultando por LPCO: " + itemLPCO + " (" + n.ToString() + " de " + total.ToString() + ")";
                            strAux2 = " (" + itemLPCO + " (" + n.ToString() + " de " + total.ToString() + "))";

                            SetControlPropertyValue(label3, "text", str);

                            if (!consulta.RealizarConsultaLPCO(conteudo.CD_DUE_NF_LPCO, conteudo.IC_CONTINGENCIA, itemLPCO, Autentica))
                            {
                                SetControlPropertyValue(label3, "text", "Erro ao consultar LPCO: " + itemLPCO);
                                //break;
                            }
                        }

                        n = n + 1;
                        if (n <= progressBar1.Maximum)
                            SetControlPropertyValue(progressBar1, "value", n);

                        Thread.Sleep(1000);
                    }
                    bLPCO2 = true;

                    SetControlPropertyValue(progressBar1, "value", 0);
                }
            }
            catch(Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "RealizarConsulta");
            }
        }


        private void WebHooksLPCO()
        {
            try
            {
                while (1 == 1)
                {
                    bLPCO = false;
                    Lpco lpco = new Lpco();
                    List<DUE.camposDUEPesquisa> lista = lpco.retornaConsultaLPCOWebHooks();
                    int total = lista.Count;
                    int n = 0;
                    SetControlPropertyValue(pgrDeadLineDia, "value", n);
                    SetControlPropertyValue(pgrDeadLineDia, "Maximum", total);
                    SetControlPropertyValue(pgrDeadLineDia, "Minimum", 0);

                    string str = "";
                    foreach (var conteudo in lista)
                    {
                        n = n + 1;

                        str = "Recebendo LPCO por PUSH: " + " (" + n.ToString() + " de " + total.ToString() + ")";

                        SetControlPropertyValue(lblDeadLineLPCO, "text", str);
                        ExportRobo.Model.Lpco.retornoLPCO retorno = new ExportRobo.Model.Lpco.retornoLPCO();

                        retorno = SimpleJson.DeserializeObject<ExportRobo.Model.Lpco.retornoLPCO>(conteudo.DS_INCOMING);

                        if (lpco.AlimentarRetornoAcompanhamentoLPCO(conteudo.CD_DUE, retorno, conteudo.DS_INCOMING) == null)
                        {
                            //SetControlPropertyValue(lblDeadLineLPCO, "text", "LPCO Não encontrada: " + retorno.numeroLPCO);
                        }

                        if (n <= pgrDeadLineDia.Maximum)
                            SetControlPropertyValue(pgrDeadLineDia, "value", n);

                    }


                    SetControlPropertyValue(pgrDeadLineDia, "value", 0);
                    str = "Última consulta: " + string.Format("{0:dd/MM/yyyy HH:mm:ss}", DateTime.Now);
                    SetControlPropertyValue(lblDeadLineLPCO, "text", str);
                    Thread.Sleep(10000);
                    bLPCO = true;
                }
            }
            catch(Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "RealizarConsulta");
            }
        }


        private void tmrAverbado_Tick(object sender, EventArgs e)
        {
            DateTime dtInicial = Convert.ToDateTime(String.Format("{0:dd/MM/yyyy}", DateTime.Now) + " 05:00:01");
            DateTime dtFinal = Convert.ToDateTime(String.Format("{0:dd/MM/yyyy}", DateTime.Now) + " 08:00:00");

            //DateTime dtInicialTarde = Convert.ToDateTime(String.Format("{0:dd/MM/yyyy}", DateTime.Now) + " 14:00:01");
            //DateTime dtFinalTarde = Convert.ToDateTime(String.Format("{0:dd/MM/yyyy}", DateTime.Now) + " 15:30:00");

            //if ((DateTime.Now >= dtInicial && DateTime.Now <= dtFinal && bAverbado) || (DateTime.Now >= dtInicialTarde && DateTime.Now <= dtFinalTarde && bAverbado))
            //if ((DateTime.Now >= dtInicial && DateTime.Now <= dtFinal && bAverbado))
            if ((bAverbado))
            {
                tmrAverbado.Enabled = false;
                //tmrAverbado.Interval = 300000;
                tmrAverbado.Interval = 1000;
                bAverbado = false;
                tmrAverbado.Enabled = true;
                Thread trd = new Thread(new ThreadStart(this.Tarefa2));
                trd.IsBackground = true;
                trd.Start();
                lblAverbado.Text = "Última consulta " + string.Format("{0:dd/MM/yyyy HH:mm:ss}", DateTime.Now) + strAux;
            }


        }

        private void tmrLPCO_Tick(object sender, EventArgs e)
        {

            tmrLPCO.Enabled = false;
            if (diaAtual != DateTime.Now.Date)
            {
                contador = 1;
                diaAtual = DateTime.Now.Date;
            }

            if (bLPCO)
            {

                //btnListarLPCO_Click(sender, e);
                bLPCO = false;
                Thread trd = new Thread(new ThreadStart(this.WebHooksLPCO));
                trd.IsBackground = true;
                trd.Start();
                lblDeadLineLPCO.Text = "Última consulta " + string.Format("{0:dd/MM/yyyy HH:mm:ss}", DateTime.Now) + strAux2;
            }


            Application.DoEvents();
        }

        private void btnConsultarLPCO_Click(object sender, EventArgs e)
        {
            if (sender.ToString() == "System.Windows.Forms.Button, Text: Consultar LPCO")
            {
                iTempo = 0;
                tmrLPCO.Enabled = false;
                bDeadLine = true;
            }
            PortalUnicoSiscomex portal = new PortalUnicoSiscomex();
            ConsultarPortal consulta = new ConsultarPortal();
            int total = dgLpco.Rows.Count;
            pgrDeadLineDia.Value = 0;
            pgrDeadLineDia.Maximum = total;
            pgrDeadLineDia.Minimum = 0;
            /*
            if (Autentica == null)
            {
                portal.Autenticar();
                if (portal.Autenticacao != null)
                {
                    Autentica = portal.Autenticacao;
                }
            }
            */
            foreach (DataGridViewRow item in dgLpco.Rows)
            {
                if (bDeadLine == false)
                    break;
                lblDeadLineLPCO.Text = "Consultando LPCO: (" + contadord.ToString() + ") " + item.Cells[5].Value.ToString() + " (" + pgrDeadLineDia.Value.ToString() + " de " + total.ToString() + ")";
                if (!consulta.RealizarConsultaLPCO(int.Parse(item.Cells[0].Value.ToString()), int.Parse(item.Cells[16].Value.ToString()), item.Cells[5].Value.ToString(), Autentica))
                {
                    // Autentica = null;
                    break;
                }

                pgrDeadLineDia.Value = pgrDeadLineDia.Value + 1;

                Application.DoEvents();
                Thread.Sleep(3000);

            }
            contadord++;
            CalculaTempoQtd();
            if (sender.ToString() == "System.Windows.Forms.Button, Text: Consultar DUE")
            {
                tmrDUE.Enabled = true;
            }

        }

        private void btnListarLPCO_Click(object sender, EventArgs e)
        {
            Lpco lpco = new Lpco();
            List<Lpco.camposLPCO> lista = lpco.retornaDadosLPCO(txtLpco.Text);
            dgLpco.DataSource = lista;

            dgLpco.Columns[0].HeaderText = "Código";
            dgLpco.Columns[1].HeaderText = "Dt. Registro";
            dgLpco.Columns[2].HeaderText = "Nr. Processo";

            dgLpco.Columns[3].HeaderText = "Exportador";
            dgLpco.Columns[4].HeaderText = "Referência";
            dgLpco.Columns[5].HeaderText = "Nr. LPCO";
            dgLpco.Columns[6].HeaderText = "Situação";
            dgLpco.Columns[7].HeaderText = "Nr. Container";
            dgLpco.Columns[8].HeaderText = "Dead Line Draft";
            dgLpco.Columns[9].HeaderText = "Dead Line Carga";
            dgLpco.Columns[10].HeaderText = "Nr. CSI";
            dgLpco.Columns[11].HeaderText = "Nr. Lacre";
            dgLpco.Columns[12].HeaderText = "Unidade Vigiagro";
            dgLpco.Columns[13].HeaderText = "Situação";
            dgLpco.Columns[14].HeaderText = "DUE";
            dgLpco.Columns[15].HeaderText = "RUC";
            dgLpco.Columns[16].HeaderText = "Contigência";

            dgLpco.Columns[0].Width = 140;
            dgLpco.Columns[1].Width = 140;
            dgLpco.Columns[2].Width = 120;
            dgLpco.Columns[3].Width = 120;
            dgLpco.Columns[4].Width = 120;
            dgLpco.Columns[5].Width = 120;
            dgLpco.Columns[6].Width = 120;
            dgLpco.Columns[7].Width = 120;
            dgLpco.Columns[8].Width = 120;
            dgLpco.Columns[9].Width = 120;
            dgLpco.Columns[10].Width = 120;
            dgLpco.Columns[11].Width = 120;
            dgLpco.Columns[12].Width = 120;
            dgLpco.Columns[13].Width = 120;
            dgLpco.Columns[14].Width = 120;
            dgLpco.Columns[15].Width = 120;
            dgLpco.Columns[16].Width = 120;

            dgLpco.Columns[14].Visible = false;
        }

        private void btnConsultarSD_Click_1(object sender, EventArgs e)
        {

        }

        private void btnConsultarLPCO_Click_1(object sender, EventArgs e)
        {
            ConsultarLPCO();
        }

        private void tmrWebHooks_Tick(object sender, EventArgs e)
        {
            if (bWebHooks)
            {
                tmrWebHooks.Enabled = false;
                bWebHooks = false;
                Thread trd = new Thread(new ThreadStart(this.TarefaWebHooks));
                trd.IsBackground = true;
                trd.Start();
                lblWebHooks.Text = "Última consulta " + string.Format("{0:dd/MM/yyyy HH:mm:ss}", DateTime.Now);
                tmrWebHooks.Enabled = true;
            }
        }

        private void tmrLPCOManual_Tick(object sender, EventArgs e)
        {

            tmrLPCOManual.Enabled = false;
            if (bLPCO2)
            {

                //btnListarLPCO_Click(sender, e);
                bLPCO2 = false;
                Thread trd = new Thread(new ThreadStart(this.ConsultarLPCO));
                trd.IsBackground = true;
                trd.Start();
                lblDeadLineLPCO.Text = "Última consulta " + string.Format("{0:dd/MM/yyyy HH:mm:ss}", DateTime.Now);
            }
            tmrLPCOManual.Enabled = true;

            Application.DoEvents();
        }

        private void tmrACS_Tick(object sender, EventArgs e)
        {
            tmrACS.Enabled = false;

            if (bACS)
            {
                bACS = false;
                Thread trd = new Thread(new ThreadStart(this.TarefaConsultaACS));
                trd.IsBackground = true;
                trd.Start();

            }

            tmrACS.Enabled = true;

            Application.DoEvents();
        }

        private void testarEnvioMinervaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string valorRetorando = Interaction.InputBox("Digete o número da Ordem", "", "", 100, 200);

            DUE due = new DUE();
            List<camposDUE> dadosDUE = due.retornaDadosProcesso(valorRetorando);


            if (dadosDUE.FirstOrDefault().CD_GRUPOCLI == 1)
            {
                //Disparar WSMinerva

                //WSMinerva wsminerva = new WSMinerva();
                foreach (var dados in dadosDUE)
                {

                    //wsminerva.TransmitirDadosMinerva(dados, DateTime.Now);

                }
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void enviarTesteLPCOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Email email = new Email();
            email.EnviaEmailLPCO("fabriciocardoso@sateldespachos.com.br", "RESPOSTA_EXIGENCIA", DateTime.Now, "E2300577590", null, "");
        }

        private void pnlTotalDUE_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            DUIMP duimp = new DUIMP();
            duimp.verificaArquivo(ref pgbTributos, ref lblTratamento);
        }


        private void tmrDiagnosticoDUIMP_Tick(object sender, EventArgs e)
        {
            tmrDiagnosticoDUIMP.Enabled = false;

            if (bDiagnostico)
            {
                bDiagnostico = false;
                Thread trdDiagnosticoDUIImp = new Thread(new ThreadStart(this.tarefaWebHooksDiagnosticoDUImp));
                trdDiagnosticoDUIImp.IsBackground = true;
                trdDiagnosticoDUIImp.Start();
            }

            tmrDiagnosticoDUIMP.Enabled = true;
            Application.DoEvents();
        }
        
        private void tarefaWebHooksDiagnosticoDUImp()
        {
            try
            {
                
                    bDiagnostico = false;
                    DUIMPDiagnostico diagnostico = new DUIMPDiagnostico();
                    List<DUIMPDiagnostico.camposDiagnosticoPesquisa> lista = diagnostico.retornaConsultaDiagnosticoDUImpWebHooks();
                    int total = lista.Count;
                    int n = 0;
                    SetControlPropertyValue(pgDiagnosticoDUIMP, "value", n);
                    SetControlPropertyValue(pgDiagnosticoDUIMP, "Maximum", total);
                    SetControlPropertyValue(pgDiagnosticoDUIMP, "Minimum", 0);

                    string str = "";
                    foreach (var conteudo in lista)
                    {
                        n = n + 1;

                        str = "Recebendo DUIMP Diagnostico por PUSH: " + " (" + n.ToString() + " de " + total.ToString() + ")";

                        SetControlPropertyValue(lblDiagnosticoDUIMP, "text", str);

                        if (diagnostico.AlimentarRetornoDUIMPDiagnostico(conteudo.ID_LOG, conteudo.DS_INCOMING) == true)
                        {
                            //SetControlPropertyValue(lblDiagnosticoDUIMP, "text", "DUIMP Não encontrada: " + retorno.identificacao.numero);
                        }

                        if (n <= pgrDeadLineDia.Maximum)
                            SetControlPropertyValue(pgDiagnosticoDUIMP, "value", n);
                    }

                    SetControlPropertyValue(pgDiagnosticoDUIMP, "value", 0);
                    str = "Última consulta: " + string.Format("{0:dd/MM/yyyy HH:mm:ss}", DateTime.Now);
                    SetControlPropertyValue(lblDiagnosticoDUIMP, "text", str);
                    Thread.Sleep(10000);
                    bDiagnostico = true;
                
            }
            catch (Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "RealizarConsulta");
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void btnConsultarDeadLineLPCO_Click(object sender, EventArgs e)
        {

        }
    }
}
