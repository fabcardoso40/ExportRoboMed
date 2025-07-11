using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using ExportRobo.DataBase;
using Microsoft.Exchange.WebServices.Data;

namespace ExportRobo.Model
{
    class Email
    {
        private string dsAssunto;
        private string dsCorpoEmail;
        private List<string> anexos = new List<string>();
        Model1Container db = new Model1Container();
        Geral geral = new Geral();
        Lpco lpc = new Lpco();
        private string From;

        public void EnviaEmailDUE(string to, string dsSituacao, DateTime? dtSituacao, string nrDUE, List<string> Arquivo, DUE.camposDUE cliente)
        {
            string dsCliente = "";
            string nrProcesso = "";
            string nrRUC = "";
            string dtProcesso = "";
            string dtDesembaraco = "";
            string dtsSituacao = "";
            string dtCanalVermelho = "";
            string dsReferencia = "";
            string dtDeadLine = "";
            

            /*
             Grava um log de envio do email
             */



            /*
            var cliente = (from p in db.PROCESSOS
                           join due in db.DUE on p.CD_PROCESSO equals due.CD_PROCESSO
                           join e in db.ENTIDADE on p.CD_CLIENTE equals e.CD_ENTIDADE
                           where due.CD_NUMERO_DUE == nrDUE
                           select new { NM_CLIENTE = e.NM_FANTASIA_ENTIDADE, NRPROCESSO = p.CD_NUMERO_PROCESSO, DTPROCESSO = p.DT_ABERTURA_PROCESSO, DSREFERENCIA = p.DS_REFERENCIA_CLIENTE, DTDESEMBARACO = due.DT_DESEMBARACO, DTCANALVERMELHO = due.DT_CANAL_VERMELHO }).FirstOrDefault();
            
            */
            if (cliente != null)
            {
                dsCliente = cliente.DS_EXPORTADOR;
                nrProcesso = cliente.NR_PROCESSO;
                dtProcesso = String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DT_DUE);
                dtDesembaraco = String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DT_DESEMBARACO);
                dtsSituacao = String.Format("{0:dd/MM/yyyy HH:mm}", dtSituacao);
                dtCanalVermelho = String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DT_CANAL_VERMELHO);
                dtDeadLine = String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DT_DEADLINE_CARGA);

                dsReferencia = cliente.DS_REFERENCIA;
                nrRUC = cliente.CD_NUMERO_RUC;
                

            }
            dsCorpoEmail = "";
            dsAssunto = "AVISO DUE - " + nrDUE + " - " + dsSituacao;
            
            dsCorpoEmail = "<b>" + dsCliente + "</b><br />";
            dsCorpoEmail += "<b>Processo: </b>" + nrProcesso + "<br />";
            dsCorpoEmail += "<b>Referência: </b>" + dsReferencia + "<br />";
            dsCorpoEmail += "<b>Data Registro DUE: </b>" + dtProcesso + "<br />";
            dsCorpoEmail += "<b>Dead Line Carga: </b>" + dtDeadLine + "<br />";
            dsCorpoEmail += "<b>DUE: </b>" + nrDUE + "<br />";
            dsCorpoEmail += "<b>RUC: </b>" + nrRUC + "<br />";
            dsCorpoEmail += "<b>Container: </b>" + cliente.NR_CONTAINER + "<br />";
            
            if (dsSituacao.Contains("CANAL VERMELHO"))
                dsCorpoEmail += "<b>Data Canal Vermelho: </b>" + dtCanalVermelho + "<br />";
            else if (dsSituacao.Contains("DESEMBARAÇADA"))
                dsCorpoEmail += "<b>Data Desembaraço: </b>" + dtDesembaraco + "<br />";
            else
                dsCorpoEmail += "<b>Data Situação: </b>" + dtsSituacao + "<br />";
            From = ConfigurationSettings.AppSettings["emailCliente"].ToString();
            anexos.Clear();
            for (int x = 0; x < Arquivo.Count; x++)
                anexos.Add(Arquivo[x]);

            LOG_EMAILS_ENVIADOS log = new LOG_EMAILS_ENVIADOS();
            log.DS_EMAIL_DESTINO = to;
            log.DS_ASSUNTO = dsAssunto;
            log.DS_MENSAGEM = dsCorpoEmail;
            db.LOG_EMAILS_ENVIADOS.Add(log);
            db.SaveChanges();

            EnviarEmailComAnexo(to);
        }

        public void EnviaEmailDUETerminalDespacho(string to, string dsSituacao, DateTime? dtSituacao, string nrDUE, List<string> Arquivo, DUE.camposDUE cliente)
        {
            string dsCliente = "";
            string nrProcesso = "";
            string nrRUC = "";
            string dtProcesso = "";
            string dtDesembaraco = "";
            string dtsSituacao = "";
            string dtCanalVermelho = "";
            string dsReferencia = "";
            string dtDeadLine = "";
            string dsTerminalProcesso = "";
            string dsTerminalDUE = "";

            /*
             Grava um log de envio do email
             */



            /*
            var cliente = (from p in db.PROCESSOS
                           join due in db.DUE on p.CD_PROCESSO equals due.CD_PROCESSO
                           join e in db.ENTIDADE on p.CD_CLIENTE equals e.CD_ENTIDADE
                           where due.CD_NUMERO_DUE == nrDUE
                           select new { NM_CLIENTE = e.NM_FANTASIA_ENTIDADE, NRPROCESSO = p.CD_NUMERO_PROCESSO, DTPROCESSO = p.DT_ABERTURA_PROCESSO, DSREFERENCIA = p.DS_REFERENCIA_CLIENTE, DTDESEMBARACO = due.DT_DESEMBARACO, DTCANALVERMELHO = due.DT_CANAL_VERMELHO }).FirstOrDefault();
            
            */
            if (cliente != null)
            {
                dsCliente = cliente.DS_EXPORTADOR;
                nrProcesso = cliente.NR_PROCESSO;
                dtProcesso = String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DT_DUE);
                dtDesembaraco = String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DT_DESEMBARACO);
                dtsSituacao = String.Format("{0:dd/MM/yyyy HH:mm}", dtSituacao);
                dtCanalVermelho = String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DT_CANAL_VERMELHO);
                dtDeadLine = String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DT_DEADLINE_CARGA);
                dsReferencia = cliente.DS_REFERENCIA;
                dsTerminalProcesso = cliente.DS_TERMINAL_ATRACACAO;
                dsTerminalDUE = cliente.NM_RECINTO_EMBARQUE;

                nrRUC = cliente.CD_NUMERO_RUC;

            }
            dsCorpoEmail = "";
            dsAssunto = "AVISO DUE - DIVERGÊNCIA DE TERMINAL - " + nrDUE + " - " + dsSituacao;
            dsCorpoEmail = "<b>DUE desembaraçada com divergência de Terminal entre o Processo e o registrado.</b><br />";
            dsCorpoEmail = "<b>" + dsCliente + "</b>";
            dsCorpoEmail += "<b>Processo: </b>" + nrProcesso + "<br />";
            dsCorpoEmail += "<b>Referência: </b>" + dsReferencia + "<br />";
            dsCorpoEmail = "<b>Data Registro DUE: </b>" + dtProcesso + "<br />";
            dsCorpoEmail += "<b>DUE: </b>" + nrDUE + "<br />";
            dsCorpoEmail += "<b>RUC: </b>" + nrRUC + "<br />";
            dsCorpoEmail += "<b>Container: </b>" + cliente.NR_CONTAINER + "<br />";
            dsCorpoEmail += "<b>Terminal Processo: </b>" + dsTerminalProcesso + "<br />";
            dsCorpoEmail += "<b>Terminal DUE: </b>" + dsTerminalDUE + "<br />";
            if (dsSituacao.Contains("CANAL VERMELHO"))
                dsCorpoEmail += "<b>Data Canal Vermelho: </b>" + dtCanalVermelho + "<br />";
            else if (dsSituacao.Contains("DESEMBARAÇADA"))
                dsCorpoEmail += "<b>Data Desembaraço: </b>" + dtDesembaraco + "<br />";
            else
                dsCorpoEmail += "<b>Data Situação: </b>" + dtsSituacao + "<br />";
            From = ConfigurationSettings.AppSettings["emailCliente"].ToString();
            anexos.Clear();
            for (int x = 0; x < Arquivo.Count; x++)
                anexos.Add(Arquivo[x]);

            LOG_EMAILS_ENVIADOS log = new LOG_EMAILS_ENVIADOS();
            log.DS_EMAIL_DESTINO = to;
            log.DS_ASSUNTO = dsAssunto;
            log.DS_MENSAGEM = dsCorpoEmail;
            db.LOG_EMAILS_ENVIADOS.Add(log);
            db.SaveChanges();

            EnviarEmailComAnexo(to);
        }

        public void EnviaEmailLPCO(string to, string dsSituacao, DateTime? dtSituacao, string nrLPCO, List<string> Arquivo, string Justificativa, int icContigente = 0)
        {
            string dsCliente = "";
            string nrProcesso = "";
            string nrRUC = "";
            string nrDUE = "";
            string dtProcesso = "";
            string dtDesembaraco = "";
            string dtsSituacao = "";
            string dtCanalVermelho = "";
            string dsReferencia = "";
            string dtDeadLine = "";
            string nmPortoOrigem = "";
            int? cdDUE = null;
            /*
            var cliente = (from p in db.PROCESSOS
                           join due in db.DUE on p.CD_PROCESSO equals due.CD_PROCESSO
                           join e in db.ENTIDADE on p.CD_CLIENTE equals e.CD_ENTIDADE
                           where due.CD_NUMERO_DUE == nrDUE
                           select new { NM_CLIENTE = e.NM_FANTASIA_ENTIDADE, NRPROCESSO = p.CD_NUMERO_PROCESSO, DTPROCESSO = p.DT_ABERTURA_PROCESSO, DSREFERENCIA = p.DS_REFERENCIA_CLIENTE, DTDESEMBARACO = due.DT_DESEMBARACO, DTCANALVERMELHO = due.DT_CANAL_VERMELHO }).FirstOrDefault();
            
            */
            //pega dados da lpco para enviar no e-mail
            Lpco.camposLPCO lpco = null;
            if (icContigente == 0)
                lpco = lpc.retornaDadosLPCO_DUE(nrLPCO).FirstOrDefault();
            else
                lpco = lpc.retornaDadosLPCO_Contigencia(nrLPCO).FirstOrDefault();
            if (lpco != null)
            {
                dsCliente = lpco.NM_EXPORTADOR;
                nrProcesso = lpco.NR_PROCESSO;
                dtProcesso = String.Format("{0:dd/MM/yyyy HH:mm}", lpco.DT_DEADLINE_CARGA);
                dtsSituacao = String.Format("{0:dd/MM/yyyy HH:mm}", dtSituacao);
                dtDeadLine = String.Format("{0:dd/MM/yyyy HH:mm}", lpco.DT_DEADLINE_CARGA);

                dsReferencia = lpco.DS_REFERENCIA;
                nrDUE = lpco.NR_DUE;
                nrRUC = lpco.NR_RUC;

                nmPortoOrigem = lpco.NM_PORTO_ORIGEM;
                cdDUE = lpco.CD_DUE;


            }
            else
            {
                Justificativa = "LPCO AEREO/RODOVIÁRIO INSERIDA MANUALMENTE.";
            }
            dsAssunto = "AVISO LPCO - " + nrLPCO + " - " + dsSituacao;
            dsCorpoEmail = "<b>" + dsCliente + "</b><br />";
            dsCorpoEmail += "<b>Processo: </b>" + nrProcesso + "<br />";
            dsCorpoEmail += "<b>Referência: </b>" + dsReferencia + "<br />";
            dsCorpoEmail += "<b>Data Registro LPCO: </b>" + dtProcesso + "<br />";
            dsCorpoEmail += "<b>Dead Line Carga: </b>" + dtDeadLine + "<br />";

          
            dsCorpoEmail += "<b>DUE: </b>" + nrDUE + "<br />";
            dsCorpoEmail += "<b>RUC: </b>" + nrRUC + "<br />";
            if (lpco != null)
            {
                dsCorpoEmail += "<b>Container: </b>" + lpco.nr_container + "<br />";
            }

            dsCorpoEmail += "<b>Porto de origem: </b>" + nmPortoOrigem + "<br />";
            dsCorpoEmail += "<b>Data Situação: </b>" + dtsSituacao + "<br />";
            dsCorpoEmail += "<b>Justificativa: </b>" + Justificativa + "<br />";
            From = ConfigurationSettings.AppSettings["emailCliente"].ToString();
            anexos.Clear();
            for (int x = 0; x < Arquivo.Count; x++)
                anexos.Add(Arquivo[x]);

            LOG_EMAILS_ENVIADOS log = new LOG_EMAILS_ENVIADOS();
            log.DS_EMAIL_DESTINO = to;
            log.DS_ASSUNTO = dsAssunto;
            log.DS_MENSAGEM = dsCorpoEmail;
            log.DT_ENVIO = DateTime.Now;
            
            db.LOG_EMAILS_ENVIADOS.Add(log);
            db.SaveChanges();

            EnviarEmailComAnexo(to);
            if (cdDUE != null && dsSituacao.Contains("EXIGÊNCIA"))
                geral.retornaAnalistaProcesso((int)cdDUE, "E", Justificativa, dtSituacao);
        }


        /*
        public void EnviaEmailTerminal(string to, string dsSituacao, string nrDUE, DUE.camposDUE cliente)
        {
            string dsCliente = "";
            string nrProcesso = "";
            string dtProcesso = "";
            string dtDesembaraco = "";
            string dtCanalVermelho = "";
            string dsReferencia = "";
            
            var cliente = (from p in db.PROCESSOS
                           join due in db.DUE on p.CD_PROCESSO equals due.CD_PROCESSO
                           join e in db.ENTIDADE on p.CD_CLIENTE equals e.CD_ENTIDADE
                           where due.CD_NUMERO_DUE == nrDUE
                           select new { NM_CLIENTE = e.NM_FANTASIA_ENTIDADE, NRPROCESSO = p.CD_NUMERO_PROCESSO, DTPROCESSO = p.DT_ABERTURA_PROCESSO, DSREFERENCIA = p.DS_REFERENCIA_CLIENTE, DTDESEMBARACO = due.DT_DESEMBARACO, DTCANALVERMELHO = due.DT_CANAL_VERMELHO }).FirstOrDefault();
            
            if (cliente != null)
            {
                dsCliente = cliente.DS_EXPORTADOR;
                nrProcesso = "Nosso número: " + cliente.NR_PROCESSO;
                dtProcesso = "Data Depósito"String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DT_DEPOSITO_TERMINAL_EMBARQUE);
                dtDesembaraco = String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DTDESEMBARACO);
                dtCanalVermelho = String.Format("{0:dd/MM/yyyy HH:mm}", cliente.DTCANALVERMELHO);
                dsReferencia = cliente.DSREFERENCIA;

            }
            dsAssunto = "AVISO DUE - " + nrDUE + " - " + dsSituacao;
            dsCorpoEmail = "<b>" + dsCliente + "</b><br />";
            dsCorpoEmail += "<b>Processo: </b>" + nrProcesso + "<br />";
            dsCorpoEmail += "<b>Referência: </b>" + dsReferencia + "<br />";
            dsCorpoEmail += "<b>Data Processo: </b>" + dtProcesso + "<br />";
            if (dsSituacao.Contains("CANAL VERMELHO"))
                dsCorpoEmail += "<b>Data Canal Vermelho: </b>" + dtCanalVermelho + "<br />";
            else
                dsCorpoEmail += "<b>Data Desembaraço: </b>" + dtDesembaraco + "<br />";
            From = ConfigurationSettings.AppSettings["emailCliente"].ToString();
            anexos.Clear();
            for (int x = 0; x < Arquivo.Count; x++)
                anexos.Add(Arquivo[x]);

            EnviarEmailComAnexo(to);
        }
        */

        public void EnviaEmailErro(string to, string sAssunto, string dsMsgErro)
        {
            dsAssunto = sAssunto;
            dsCorpoEmail = "E-mail enviado automáticamente  \n\r" + dsMsgErro;
            From = ConfigurationSettings.AppSettings["emailCliente"].ToString();

            EnviarEmailComAnexo(to);
        }

        public void EnviaEmailAverbado(string to, string sAssunto, string dsMsg)
        {
            dsAssunto = sAssunto;
            dsCorpoEmail = "E-mail enviado automáticamente  \n\r" + dsMsg;
            From = ConfigurationSettings.AppSettings["emailCliente"].ToString();

            EnviarEmailComAnexo(to);
        }

        private String EnviarEmailComAnexo(string to)
        {
            try
            {
                #region Propriedade de Web.Config
                string emailCliente = ConfigurationSettings.AppSettings["emailCliente"].ToString();
                string senhaCliente = ConfigurationSettings.AppSettings["senhaCliente"].ToString();
                string ServidorEntradaSaida = ConfigurationSettings.AppSettings["ServidorEntradaSaida"].ToString();
                #endregion

                #region Metodo de Envio de Email
                DateTime _dtNow = DateTime.UtcNow;

                MailMessage message = new MailMessage();
                SmtpClient smtp = new SmtpClient();
                message.From = new MailAddress(ConfigurationSettings.AppSettings["emailSistema"].ToString());

                foreach (var address in to.Split(new[] { ";" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    message.To.Add(new MailAddress(address));
                }
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                message.Subject = dsAssunto;
                message.Body = dsCorpoEmail;
                message.IsBodyHtml = true;

                foreach (var item in anexos)
                {
                    string attachmentFilename = item.ToString();
                    System.Net.Mail.Attachment itemx = new System.Net.Mail.Attachment(attachmentFilename);

                    message.Attachments.Add(itemx);
                }

                smtp.Port = 587;
                smtp.Host = ServidorEntradaSaida;
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(emailCliente, senhaCliente);
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Send(message);


                /*

                ExchangeService myservice = new ExchangeService(ExchangeVersion.Exchange2010_SP2);
                myservice.Credentials = new WebCredentials(emailCliente, senhaCliente);
                myservice.Url = new Uri(ServidorEntradaSaida);

                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                EmailMessage message = new EmailMessage(myservice);

                message.Subject = dsAssunto;
                message.Body = dsCorpoEmail;

                string[] sPara = to.Split(';');

                for (int x = 0; x <= sPara.Length - 1; x++)
                {
                    if (sPara[x] != "")
                        message.ToRecipients.Add(sPara[x]);
                }

                foreach (var item in anexos)
                {
                    string attachmentFilename = item.ToString();
                    message.Attachments.AddFileAttachment(attachmentFilename);
                }

                message.Send();
                */
                #endregion Metodo de Envio de Email

                /*  #region Propriedade de Web.Config
                string emailCliente = ConfigurationSettings.AppSettings["emailCliente"].ToString();
                string senhaCliente = ConfigurationSettings.AppSettings["senhaCliente"].ToString();
                string PortaEntrada = ConfigurationSettings.AppSettings["PortaEntrada"].ToString();
                string PortaSaida = ConfigurationSettings.AppSettings["PortaSaida"].ToString();
                string ServidorEntradaSaida = ConfigurationSettings.AppSettings["ServidorEntradaSaida"].ToString();
                string Autentica = ConfigurationSettings.AppSettings["Autenticacao"].ToString();
                #endregion

                #region Metodo de Envio de Email
                DateTime _dtNow = DateTime.UtcNow;

                MailMessage mailMessage = new MailMessage();

                if (From == "" || From == null)
                {
                    From = emailCliente;
                }

                mailMessage.From = new MailAddress(From.Replace(';', ','));

                string[] sPara = to.Split(';');

                for (int x = 0; x <= sPara.Length - 1; x++)
                {
                    if (sPara[x] != "")
                        mailMessage.To.Add(sPara[x]);
                }

                string[] sCC = cc.Split(';');

                for (int x = 0; x <= sCC.Length - 1; x++)
                {
                    if (sCC[x] != "")
                        mailMessage.CC.Add(sCC[x]);
                }

                //if (!String.IsNullOrEmpty(Cc))
                mailMessage.Subject = dsAssunto;

                mailMessage.SubjectEncoding = System.Text.Encoding.UTF8;
                mailMessage.IsBodyHtml = true;
                mailMessage.Body = dsCorpoEmail;
                mailMessage.BodyEncoding = System.Text.Encoding.UTF8;
                mailMessage.Priority = MailPriority.Normal;

                foreach (var item in anexos)
                {
                    string attachmentFilename = item.ToString();
                    Attachment attachment = new Attachment(attachmentFilename, MediaTypeNames.Application.Octet);
                    mailMessage.Attachments.Add(attachment);

                    //mailMessage.Attachments.Add(new Attachment(item.ToString()));
                }

                SmtpClient smtpClient = new SmtpClient();
                smtpClient.Host = ServidorEntradaSaida;
                smtpClient.Port = int.Parse(PortaSaida);
                if (Autentica == "1") //Caso precise de autenticação
                {
                    smtpClient.Credentials = new NetworkCredential(emailCliente, senhaCliente);
                }

                smtpClient.Send(mailMessage);

                mailMessage.Dispose();
                #endregion
                */
                return "Dados enviado com sucesso.";
            }
            catch (Exception ex) { return "Nao foi possivel enviar dados. Tente mais tarde " + ex.Message; }
        }

        /*
        private String EnviarEmailComAnexo(string to)
        {
            try
            {

                #region Propriedade de Web.Config
                string emailCliente = ConfigurationSettings.AppSettings["emailCliente"].ToString();
                string senhaCliente = ConfigurationSettings.AppSettings["senhaCliente"].ToString();
                string PortaEntrada = ConfigurationSettings.AppSettings["PortaEntrada"].ToString();
                string PortaSaida = ConfigurationSettings.AppSettings["PortaSaida"].ToString();
                string ServidorEntradaSaida = ConfigurationSettings.AppSettings["ServidorEntradaSaida"].ToString();
                string Autentica = ConfigurationSettings.AppSettings["Autenticacao"].ToString();
                #endregion

                #region Metodo de Envio de Email
                DateTime _dtNow = DateTime.UtcNow;

                MailMessage mailMessage = new MailMessage();

                mailMessage.From = new MailAddress(From.Replace(';', ','));

                string[] sPara = to.Split(';');

                for (int x = 0; x <= sPara.Length - 1; x++)
                {
                    if (sPara[x] != "")
                        mailMessage.To.Add(sPara[x]);
                }

                //if (!String.IsNullOrEmpty(Cc))
                mailMessage.Subject = dsAssunto;

                mailMessage.SubjectEncoding = System.Text.Encoding.UTF8;
                mailMessage.IsBodyHtml = true;
                mailMessage.Body = dsCorpoEmail;
                mailMessage.BodyEncoding = System.Text.Encoding.UTF8;
                mailMessage.Priority = MailPriority.Normal;

                foreach (var item in anexos)
                {
                    string attachmentFilename = item.ToString();
                    Attachment attachment = new Attachment(attachmentFilename, MediaTypeNames.Application.Octet);
                    mailMessage.Attachments.Add(attachment);

                    //mailMessage.Attachments.Add(new Attachment(item.ToString()));
                }

                SmtpClient smtpClient = new SmtpClient();
                smtpClient.Host = ServidorEntradaSaida;
                smtpClient.Port = int.Parse(PortaSaida);
                if (Autentica == "1") //Caso precise de autenticação
                {
                    smtpClient.Credentials = new NetworkCredential(emailCliente, senhaCliente);
                }

                smtpClient.Send(mailMessage);

                mailMessage.Dispose();
                #endregion

                return "Dados enviado com sucesso.";
            }
            catch (Exception ex) { return "Nao foi possivel enviar dados. Tente mais tarde " + ex.Message; }
        }
         */
    }
}
