using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExportRobo.DataBase;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Data.Entity.Validation;


namespace ExportRobo.Model
{
    public class Geral
    {
        Model1Container db = new Model1Container();
        public string caminhoRaizLogDUE = "";
        public string nmCertificado = ConfigurationSettings.AppSettings["certificadoUtilizado"].ToString();
        public int linha = 0;
        //public string nmCertificado = "FELIPE PUGLIESE ALVES FERREIRA:26233345871";

        public static string emailDiretoria = ConfigurationSettings.AppSettings["emailDiretoria"].ToString();
        public static int iTempo = int.Parse(ConfigurationSettings.AppSettings["iTempoConsulta"].ToString()) * 60;
        public static string emailCanalVermelho = ConfigurationSettings.AppSettings["emailCanalVermelho"].ToString();
        public bool bEnviaSuporte = (ConfigurationSettings.AppSettings["EnviarEmailparaSuporte"].ToString() == "Sim");
        public string strEmailSuporte = ConfigurationSettings.AppSettings["emailSuporte"].ToString();
        public string strEmailDesembaraco = ConfigurationSettings.AppSettings["emailDesembaraco"].ToString();
        public string strEmailDUE = ConfigurationSettings.AppSettings["emailDUE"].ToString();
        public string strEmailLPCO = ConfigurationSettings.AppSettings["emailLPCOExigencia"].ToString();
        public class camposDUE
        {

            public int CD_DUE { get; set; }
            public int? CD_PROCESSO { get; set; }
            public int? CD_PROCESSORESERVA { get; set; }
            public int? CD_RESERVA { get; set; }
            public int? CD_GRUPOCLI { get; set; }
            public int? SG_TIPO_DUE { get; set; }

            public string NR_PROCESSO { get; set; }

            public string NR_CNPJ { get; set; }

            public string NR_NFE { get; set; }

            public string NR_CHAVE_ACESSO { get; set; }

            public string DS_REFERENCIA { get; set; }

            public DateTime? DT_DUE { get; set; }

            public DateTime? DT_TRANSMISSAO { get; set; }

            public DateTime? DT_DESEMBARACO { get; set; }

            public string CD_NUMERO_DUE { get; set; }

            public string CD_NUMERO_RUC { get; set; }

            public string STR_CODIGOMOEDA { get; set; }

            public string DS_SITUACAO { get; set; }
            public int? CD_EXPORTADOR { get; set; }

            public string DS_EXPORTADOR { get; set; }

            public string CD_FORMA_EXPORTACAO { get; set; }

            public string NM_FORMA_EXPORTACAO { get; set; }

            public string STR_CODIGOUNIDADERF_DESPACHO { get; set; }

            public string NM_DESPACHO { get; set; }

            public string CD_RECINTO_DESPACHO { get; set; }

            public int? IC_RECINTO_ADUANEIRO_DESPACHO { get; set; }

            public string NM_RECINTO_DESPACHO { get; set; }

            public string STR_CODIGOUNIDADERF_EMBARQUE { get; set; }

            public string NM_EMBARQUE { get; set; }

            public string NM_RECINTO { get; set; }

            public string CD_RECINTO_EMBARQUE { get; set; }

            public int? IC_RECINTO_ADUANEIRO_EMBARQUE { get; set; }

            public string NM_RECINTO_EMBARQUE { get; set; }

            public string DS_REFERENCIA_ENDERECO { get; set; }

            public string DS_INFORMACOES_COMPLEMENTARES { get; set; }

            public int? CD_VIA_TRANSPORTE_ESPECIAL { get; set; }

            public decimal? VL_FRETE_INTERNACIONAL { get; set; }

            public bool? IC_EMBUTIDO { get; set; }

            public int? CD_USUARIO_DUE { get; set; }

            public string NM_USUARIO { get; set; }
            public int? CD_USUARIO_TRANSMISSAO { get; set; }

            public string NM_USUARIO_TRANSMISSAO { get; set; }

            public string NM_USUARIO_RETIFICACAO { get; set; }

            public decimal? VL_DESCONTO { get; set; }

            public int? IC_STATUS_PARA_ENVIO_TRANSMISSAO { get; set; }
            public bool? SG_FRETE_INTERNACIONAL_EMBUTIDO { get; set; }
            public bool? SG_SEGURO_INTERNACIONAL_EMBUTIDO { get; set; }

            public decimal? VL_SEGURO { get; set; }

            public int CD_TEXTO_DUE { get; set; }

            public int? CD_NAVIO { get; set; }
            public int? CD_DESTINO { get; set; }
            public string DS_NAVIO { get; set; }
            public DateTime? DT_DEADLINE_CARGA { get; set; }
            public DateTime? DT_ETA { get; set; }
            public DateTime? DT_DEADLINE_DRAFT { get; set; }
            public string DS_TERMINAL_ATRACACAO { get; set; }
            public string DS_BOOKING { get; set; }
            public string DS_ORIGEM { get; set; }
            public string DS_DESTINO { get; set; }
            public string DS_ARMADOR { get; set; }
            public string NR_CONTAINER { get; set; }
            public string DS_ARQUIVO_XML { get; set; }
            public DateTime? DT_DEPOSITO_REDEX { get; set; }
            public DateTime? DT_DEPOSITO_TERMINAL_EMBARQUE { get; set; }
            public string DS_EMAIL_RECINTO_DESPACHO { get; set; }
            public string DS_EMAIL_RECINTO_EMBARQUE { get; set; }
            public DateTime? DT_CANAL_VERMELHO { get; set; }
            public int? CD_ORIGEM { get; set; }
            public int? CD_RECINTO_EMBARQUE_PROCESSO { get; set; }
            public int? CD_RECINTO_EMBARQUE_ENTIDADE { get; set; }

            public string NM_TERMINAL_REDEX { get; set; }

            public DateTime? DT_SAIDA_NAVIO { get; set; }
            public DateTime? DT_TERMINAL_REDEX { get; set; }
            public DateTime? DT_TERMINAL_ATRACACAO { get; set; }
            public DateTime? DT_CRIACAO_BL { get; set; }
            public DateTime? DT_AVERBADO { get; set; }

            public string DS_TERMINAL_ATRACACAO_MINERVA { get; set; }

            public DateTime? DT_CHEGADA_CSI { get; set; }
            public DateTime? DT_ENVIO_DOCS { get; set; }
            public string DS_ENVIO_DOCS { get; set; }
            public DateTime? DT_ENVIO_COURRIER { get; set; }
            public DateTime? DT_EMBARQUE { get; set; }

            public string DS_COURRIER { get; set; }
            public string NR_COURRIER { get; set; }
            public string NR_BL { get; set; }
            public string NR_CSI { get; set; }
            public string CD_CHAVE_ACESSO { get; set; }
            public string NR_CHAVE_NF { get; set; }
            public DateTime? DT_BL_REAL { get; set; }



        }
        public class camposDUEPesquisa
        {
            public DateTime? DT_PROCESSO { get; set; }
            public string NR_PROCESSO { get; set; }
            public DateTime? DT_REGISTRO { get; set; }
            public DateTime? DT_DEAD_LINE_CARGA { get; set; }
            public string NR_DUE { get; set; }
            public string NR_RUC { get; set; }
            public string NM_USUARIO_REGISTRO { get; set; }
            public DateTime? DT_DESEMBARACO { get; set; }
            public int? CD_SITUACAO { get; set; }
            public string DS_SITUACAO { get; set; }
            public int? CD_BLOQUEIO { get; set; }
            public int? CD_CONTROLE_ADM { get; set; }
            public string DS_TERMINAL_REDEX { get; set; }
            public string DS_EVIO_REDEX { get; set; }
            public string DS_TERMINAL_EMBARQUE { get; set; }
            public string DS_EVIO_EMBARQUE { get; set; }
            public int CD_DUE { get; set; }
            public int IC_CONTIGENTE { get; set; }
            public string DS_INCOMING { get; set; }
            public int CD_HIST_DUE { get; set; }

        }



        public string CriaPastaDoc(string nrProcesso, int Tipo, string despacho, string strCaminhoCompleto = null)
        {

            string caminho = caminhoRaizLogDUE;
            if (strCaminhoCompleto != null)
                caminho = caminhoRaizLogDUE + "\\" + strCaminhoCompleto;
            var dirDOC = new DirectoryInfo(caminho);
            if (dirDOC.Exists == false)
            {
                dirDOC.Create();
                dirDOC.Attributes = FileAttributes.Normal;
            }
            //tagreservada.RegularPasta(dirDOC);

            //Verifica se a pasta do processo existe
            string ano = DateTime.Now.Year.ToString();
            string mes = DateTime.Now.Month.ToString();
            string dia = DateTime.Now.Day.ToString();

            string sCaminhoDestino = caminho + "\\" + ano;
            var dirProcesso = new DirectoryInfo(sCaminhoDestino);
            if (dirProcesso.Exists == false)
            {
                dirProcesso.Create();
                dirProcesso.Attributes = FileAttributes.Normal;
            }

            sCaminhoDestino = caminho + "\\" + ano + "\\" + mes;
            dirProcesso = new DirectoryInfo(sCaminhoDestino);
            if (dirProcesso.Exists == false)
            {
                dirProcesso.Create();
                dirProcesso.Attributes = FileAttributes.Normal;
            }

            sCaminhoDestino = caminho + "\\" + ano + "\\" + mes + "\\" + dia;
            dirProcesso = new DirectoryInfo(sCaminhoDestino);
            if (dirProcesso.Exists == false)
            {
                dirProcesso.Create();
                dirProcesso.Attributes = FileAttributes.Normal;
            }
            return sCaminhoDestino;
        }
        public bool InsereFollowUpProcesso(int cd_processo, int idEvento, int idUsuario, DateTime? dtData)
        {
            try
            {
                PROCESSOEVENTO _processoevento = new PROCESSOEVENTO();
                _processoevento.CD_PROCESSO = cd_processo;
                _processoevento.CD_EVENTO = idEvento;
                _processoevento.CD_USUARIO = idUsuario;
                _processoevento.DT_PROCESSOEVENTO = dtData;
                _processoevento.DT_LANCAMENTO_PROCESSOEVENTO = DateTime.Now;
                db.PROCESSOEVENTO.Add(_processoevento);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }
        public bool insereFollowUpDUE(int cd_re, int cd_usuario, DateTime dtEvento, string sgTipo)
        {
            try
            {

                db.Database.ExecuteSqlCommand("SP_INSERE_FOLLOWUP_DUE_PROCESSO " + cd_re.ToString() + ", " + cd_usuario.ToString() + ", '" + dtEvento.ToString("yyyy/MM/dd HH:mm:ss") + "', '" + sgTipo + "'");

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool insereFollowUpLPCO(int cd_re, int cd_usuario, DateTime dtEvento, string sgTipo)
        {
            try
            {

                db.Database.ExecuteSqlCommand("SP_INSERE_FOLLOWUP_LPCO_PROCESSO " + cd_re.ToString() + ", " + cd_usuario.ToString() + ", '" + dtEvento.ToString("yyyy/MM/dd HH:mm:ss") + "', '" + sgTipo + "'");

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public string retornaStatusProcesso(int processoReserva, int container)
        {

            string retval = db.Database.SqlQuery<string>(String.Format(@"select dbo.FN_RETORNA_STATUS({0}, {1})", processoReserva, container)).FirstOrDefault().ToString();
            return retval;
        }
        public void retornaAnalistaProcesso(int idDUE, string tipo, string dsSituacao, DateTime? dtSituacao, camposDUE dadosDUE)
        {

            Email email = new Email();
            List<string> anexo = new List<string>();

            var processo = (from due in db.DUE
                            join pr in db.PROCESSOS on due.CD_PROCESSO equals pr.CD_PROCESSO
                            join ge in db.GRUPOCLI_ENTIDADE on pr.CD_CLIENTE equals ge.CD_ENTIDADE into ge_Left
                            from ge_Ori in ge_Left.DefaultIfEmpty()

                            join gr in db.GRUPOCLI on ge_Ori.CD_GRUPOCLI equals gr.CD_GRUPOCLI into gr_Left
                            from gr_Ori in gr_Left.DefaultIfEmpty()

                            join u in db.USUARIO_CA on gr_Ori.CD_USUARIO equals u.CD_USUARIO into u_Left
                            from u_Ori in u_Left.DefaultIfEmpty()
                            join ent_u in db.ENTIDADE on u_Ori.CD_ENTIDADE equals ent_u.CD_ENTIDADE into ent_uLeft
                            from ent_uR in ent_uLeft.DefaultIfEmpty()
                            where due.CD_DUE == idDUE && (gr_Ori.SG_TRANSPORTE == null || gr_Ori.SG_TRANSPORTE != "I")
                            select new
                            {
                                ent_uR.EMAIL_ENTIDADE,
                                due.CD_NUMERO_DUE,
                                due.CD_NUMERO_RUC
                            }).Distinct().ToList();

            if (processo != null)
            {
                foreach (var conteudo in processo)
                {
                    if (conteudo.EMAIL_ENTIDADE != "" && conteudo.EMAIL_ENTIDADE != null)
                    {
                        string semail = conteudo.EMAIL_ENTIDADE;
                        if (tipo == "V")
                        {
                            email.EnviaEmailDUE(semail, dsSituacao, dtSituacao, conteudo.CD_NUMERO_DUE, anexo, dadosDUE);
                        }
                        if (tipo == "D")
                        {
                            email.EnviaEmailDUE(semail, dsSituacao, dtSituacao, conteudo.CD_NUMERO_DUE, anexo, dadosDUE);
                        }
                        if (tipo == "P")
                        {
                            email.EnviaEmailDUE(semail, dsSituacao, dtSituacao, conteudo.CD_NUMERO_DUE, anexo, dadosDUE);
                        }
                        if (tipo == "C")
                        {
                            email.EnviaEmailDUE(semail, dsSituacao, dtSituacao, conteudo.CD_NUMERO_DUE, anexo, dadosDUE);
                        }

                    }
                }
            }


        }
        public void retornaAnalistaProcesso(int idDUE, string tipo, string dsSituacao, DateTime? dtSituacao)
        {

            Email email = new Email();
            List<string> anexo = new List<string>();

            var processo = (from due in db.DUE
                            join pr in db.PROCESSOS on due.CD_PROCESSO equals pr.CD_PROCESSO
                            join ge in db.GRUPOCLI_ENTIDADE on pr.CD_CLIENTE equals ge.CD_ENTIDADE into ge_Left
                            from ge_Ori in ge_Left.DefaultIfEmpty()

                            join gr in db.GRUPOCLI on ge_Ori.CD_GRUPOCLI equals gr.CD_GRUPOCLI into gr_Left
                            from gr_Ori in gr_Left.DefaultIfEmpty()

                            join u in db.USUARIO_CA on gr_Ori.CD_USUARIO equals u.CD_USUARIO into u_Left
                            from u_Ori in u_Left.DefaultIfEmpty()
                            join ent_u in db.ENTIDADE on u_Ori.CD_ENTIDADE equals ent_u.CD_ENTIDADE into ent_uLeft
                            from ent_uR in ent_uLeft.DefaultIfEmpty()
                            where due.CD_DUE == idDUE && (gr_Ori.SG_SETOR == "T") && gr_Ori.SG_ANALISTA == true
                            select new
                            {
                                ent_uR.EMAIL_ENTIDADE,
                                due.CD_NUMERO_DUE,
                                due.CD_NUMERO_RUC
                            }).Distinct().ToList();

            if (processo != null)
            {
                foreach (var conteudo in processo)
                {
                    if (conteudo.EMAIL_ENTIDADE != "" && conteudo.EMAIL_ENTIDADE != null)
                    {
                        string semail = conteudo.EMAIL_ENTIDADE;
                        if (tipo == "E")
                        {
                            email.EnviaEmailLPCO(semail + ";fabriciocardoso@mdlcomex.com.br", dsSituacao, dtSituacao, conteudo.CD_NUMERO_DUE, anexo, "");
                        }


                    }
                }
            }


        }
        public void SelecionaProcessoStatus(int idDUE)
        {

            Email email = new Email();
            List<string> anexo = new List<string>();

            var processo = (from due in db.DUE
                            join p in db.PROCESSOS on due.CD_PROCESSO equals p.CD_PROCESSO
                            join pr in db.PROCESSORESERVA on p.CD_PROCESSO equals pr.CD_PROCESSO
                            join prc in db.PROCESSORESERVACONTAINER on pr.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA
                            where due.CD_DUE == idDUE
                            select new
                            {
                                p.CD_PROCESSO,
                                prc.CD_PROCESSORESERVACONTAINER
                            }).Distinct().ToList();

            if (processo != null)
            {
                foreach (var conteudo in processo)
                {

                    //Altera o status 2 para DUE EXPIRADA
                    UpdateProcessoStatus(conteudo.CD_PROCESSORESERVACONTAINER, 13482, "campoStatusEmbarque2", 1);

                }
            }


        }

        public string UpdateProcessoStatus(int cd_processo, int status, string name, int idUsuario)
        {
            PROCESSORESERVACONTAINER _processo = db.PROCESSORESERVACONTAINER.SingleOrDefault(x => x.CD_PROCESSORESERVACONTAINER == cd_processo);
            if (_processo != null)
            {
                if (name == "campoStatusEmbarque")
                {
                    if (status != 0)
                        _processo.CD_STATUS_CONTAINER = status;
                    else
                        _processo.CD_STATUS_CONTAINER = null;
                }
                else
                {
                    if (status != 0)
                        _processo.CD_STATUS_CONTAINER2 = status;
                    else
                        _processo.CD_STATUS_CONTAINER2 = null;
                }
                db.SaveChanges();
                //Grava status que cancelou o embarque
                if (status == 9)
                {
                    PROCESSORESERVA _reserva = db.PROCESSORESERVA.SingleOrDefault(x => x.CD_PROCESSORESERVA == _processo.CD_PROCESSORESERVA);
                    if (_reserva != null)
                        InsereFollowUpProcesso(_reserva.CD_PROCESSO, 50, idUsuario, DateTime.Now);
                }

                if (status != 0)
                {
                    STATUS_PROCESSO _statusProcesso = db.STATUS_PROCESSO.Single(x => x.CD_STATUS_PROCESSO == status);

                    return _statusProcesso.NM_STATUS_PROCESSO;
                }
                else
                    return "...";
            }
            else
            {
                return "";
            }

        }
        public void atualizaAtividadesdoSistema(int idDUE, int idUsuario, string dsTipo, int icContigente = 0)
        {
            try
            {
                var query = from p in db.PROCESSOS
                            join pr in db.PROCESSORESERVA
                                on p.CD_PROCESSO equals pr.CD_PROCESSO
                            join prc in db.PROCESSORESERVACONTAINER
                                on pr.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA
                            join sd in db.DUE
                                on p.CD_PROCESSO equals sd.CD_PROCESSO into sd_join
                                from sd in sd_join.DefaultIfEmpty()
                            join e in db.EMPRESA
                                on p.CD_UNIDADE_NEGOCIO equals e.CD_EMPRESA
                            select new
                            {
                                p,
                                sd,
                                e
                            };

                if (icContigente == 1)
                {
                    

                    query = query.Where(x => x.p.CD_PROCESSO == idDUE);
                }
                else
                {
                    query = query.Where(x => x.sd.CD_DUE == idDUE);
                }

                var dde = query.FirstOrDefault();
                if (dde != null)
                {
                    ATIVIDADES_RECENTES_SIGLA aTIVIDADES_RECENTES_SIGLA = db.ATIVIDADES_RECENTES_SIGLA.FirstOrDefault(x => x.SG_ATIVIDADES_RECENTES == dsTipo );
                    string dsAtividade = "";
                    string dsRecente = aTIVIDADES_RECENTES_SIGLA.NM_SIGLA_ATIVIDADES_RECENTES;
                    string dsProcesso = dde.e.DS_SIGLA_PROCESSO_EXP + "-" + dde.p.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + dde.p.CD_NUMERO_PROCESSO.Substring(0, 2);
                    string cdProcesso = dde.p.CD_PROCESSO.ToString();

                    string sdue = dde.sd == null ? dde.p.NR_DUE : dde.sd.CD_NUMERO_DUE;

                    dsAtividade = "Processo <a class=\"fw-bold text-dark\" href=\"Trafego/Index?q="+ cdProcesso + "\">" + dsProcesso + "</a> "+dsRecente+" sob DUE: <b>" + sdue + "</b>";

                    ATIVIDADES_RECENTES atividades = new ATIVIDADES_RECENTES();
                    atividades.CD_USUARIO = idUsuario;
                    atividades.DT_ATIVIDADE = DateTime.Now;
                    atividades.DS_ATIVIDADE = dsAtividade;
                    atividades.SG_ATIVIDADE = dsTipo;
                    db.ATIVIDADES_RECENTES.Add(atividades);
                    db.SaveChanges();

                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine("Erro ao inserir atividade do sistema: " + ex.Message);
            }
        }

        public void atualizaAtividadesdoSistemaLPCO(int idLPCO, int idUsuario, string dsTipo, int icContigente = 0)
        {
            try
            {
                var query = from p in db.PROCESSOS
                            join pr in db.PROCESSORESERVA
                                on p.CD_PROCESSO equals pr.CD_PROCESSO
                            join prc in db.PROCESSORESERVACONTAINER
                                on pr.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA
                            join sd in db.DUE_NF_LPCO
                                on p.CD_PROCESSO equals sd.CD_PROCESSO into sd_join
                            from sd in sd_join.DefaultIfEmpty()
                            join e in db.EMPRESA
                                on p.CD_UNIDADE_NEGOCIO equals e.CD_EMPRESA
                            select new
                            {
                                p,
                                sd,
                                e
                            };

                if (icContigente == 1)
                {


                    query = query.Where(x => x.sd.CD_PROCESSO == idLPCO);
                }
                else
                {
                    query = query.Where(x => x.sd.CD_DUE_NF_LPCO == idLPCO);
                }

                var dde = query.FirstOrDefault();
                if (dde != null)
                {
                    ATIVIDADES_RECENTES_SIGLA aTIVIDADES_RECENTES_SIGLA = db.ATIVIDADES_RECENTES_SIGLA.FirstOrDefault(x => x.SG_ATIVIDADES_RECENTES == dsTipo);
                    string dsAtividade = "";
                    string dsRecente = aTIVIDADES_RECENTES_SIGLA.NM_SIGLA_ATIVIDADES_RECENTES;
                    string dsProcesso = dde.e.DS_SIGLA_PROCESSO_EXP + "-" + dde.p.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + dde.p.CD_NUMERO_PROCESSO.Substring(0, 2);
                    string cdProcesso = dde.p.CD_PROCESSO.ToString();

                    string sdue = dde.sd.NR_LPCO??"";

                    dsAtividade = "Processo <a class=\"fw-bold text-dark\" href=\"Trafego/Index?q=" + cdProcesso + "\">" + dsProcesso + "</a> " + dsRecente + " sob LPCO: <b>" + sdue + "</b>";

                    ATIVIDADES_RECENTES atividades = new ATIVIDADES_RECENTES();
                    atividades.CD_USUARIO = idUsuario;
                    atividades.DT_ATIVIDADE = DateTime.Now;
                    atividades.DS_ATIVIDADE = dsAtividade;
                    atividades.SG_ATIVIDADE = dsTipo;
                    db.ATIVIDADES_RECENTES.Add(atividades);
                    db.SaveChanges();

                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine("Erro ao inserir atividade do sistema: " + ex.Message);
            }
        }
        public void atualizaStatusProcesso(int CD_DDE, int idUsuario)
        {


            var dde = (from p in db.PROCESSOS
                       join pr in db.PROCESSORESERVA on p.CD_PROCESSO equals pr.CD_PROCESSO
                       join prc in db.PROCESSORESERVACONTAINER on pr.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA
                       join sd in db.DUE on p.CD_PROCESSO equals sd.CD_PROCESSO
                       where sd.CD_DUE == CD_DDE
                       select new { prc.CD_PROCESSORESERVACONTAINER, prc.CD_CONTAINER }).ToList();
            foreach (var conteudo in dde)
            {

                string cdStatus = retornaStatusProcesso(conteudo.CD_PROCESSORESERVACONTAINER, conteudo.CD_CONTAINER);
                if (cdStatus != "0" && cdStatus != "")
                {
                    string[] aStatus = cdStatus.Split('_');
                    UpdateProcessoStatus(conteudo.CD_PROCESSORESERVACONTAINER, int.Parse(aStatus[0]), "campoStatusEmbarque", idUsuario);

                }
            }

            //Se for lote atualiza todos os processos ligados

            var lote = (from sd in db.DUE
                        join l in db.PROCESSO_LOTE on sd.CD_DUE equals l.CD_DUE
                        join pr in db.PROCESSORESERVA on l.CD_PROCESSO_FILHO equals pr.CD_PROCESSO
                        join prc in db.PROCESSORESERVACONTAINER on pr.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA
                        where sd.CD_DUE == CD_DDE
                        select new { prc.CD_PROCESSORESERVACONTAINER, prc.CD_CONTAINER }).ToList();
            if (lote != null)
            {
                foreach (var conteudoL in lote)
                {

                    string cdStatus = retornaStatusProcesso(conteudoL.CD_PROCESSORESERVACONTAINER, conteudoL.CD_CONTAINER);
                    if (cdStatus != "0" && cdStatus != "")
                    {
                        string[] aStatus = cdStatus.Split('_');
                        UpdateProcessoStatus(conteudoL.CD_PROCESSORESERVACONTAINER, int.Parse(aStatus[0]), "campoStatusEmbarque", idUsuario);

                    }
                }
            }

        }
        public void atualizaStatusProcesso2(int CD_PROCESSO, int idUsuario)
        {

            var dde = (from p in db.PROCESSOS
                       join pr in db.PROCESSORESERVA on p.CD_PROCESSO equals pr.CD_PROCESSO
                       join prc in db.PROCESSORESERVACONTAINER on pr.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA
                       where p.CD_PROCESSO == CD_PROCESSO
                       select new { prc.CD_PROCESSORESERVACONTAINER, prc.CD_CONTAINER }).ToList();
            foreach (var conteudo in dde)
            {

                string cdStatus = retornaStatusProcesso(conteudo.CD_PROCESSORESERVACONTAINER, conteudo.CD_CONTAINER);
                if (cdStatus != "0" && cdStatus != "")
                {
                    string[] aStatus = cdStatus.Split('_');
                    UpdateProcessoStatus(conteudo.CD_PROCESSORESERVACONTAINER, int.Parse(aStatus[0]), "campoStatusEmbarque", idUsuario);

                }
            }

        }
        public bool retornaDataConsultaDUE()
        {
            //db.xdbset.SqlQuery("storedprocedure; select * from xdbset");

            //PARAMETRO parametro = db.PARAMETRO.FirstOrDefault(p => p.NM_PARAMETRO == "HR CONSULTA DUE");

            var parametro = (from p in db.PARAMETRO
                             where p.NM_PARAMETRO == "HR CONSULTA DUE"
                             select new { p.VR_PARAMETRO }).FirstOrDefault();

            string sDataHora = parametro.VR_PARAMETRO;

            DateTime dtData = DateTime.Now;

            return (dtData >= Convert.ToDateTime(sDataHora));

        }


    }


}
