using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Data.Objects.DataClasses;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExportRobo.DataBase;
using ExportRobo.Model;
using RestSharp;
using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Runtime.Remoting.Contexts;
using System.Runtime.InteropServices;


namespace ExportRobo.Model
{
    class DUE : Geral
    {
        Model1Container db = new Model1Container();

        [EdmFunction("Store", "FN_RETORNA_CONTAINER_PROCESSO")]
        public static string FN_RETORNA_CONTAINER_PROCESSO(int? CD_PROCESSO_RESERVA)
        {
            throw new NotSupportedException("Direct calls are not supported;");
        }

        [EdmFunction("Store", "FN_RETORNA_CSI_PROCESSO")]
        public static string FN_RETORNA_CSI_PROCESSO(int? CD_PROCESSORESERVA)
        {
            throw new NotSupportedException("Direct calls are not supported;");
        }

        public static class SqlHelpers
        {
            /// <summary>
            /// Executa a função escalar FN_RETORNA_CONTAINER_PROCESSO via SQL Server
            /// </summary>
            public static string ObterContainersPorProcesso(DbContext context, int cdProcesso)
            {
                var param = new SqlParameter("@p0", cdProcesso);

                return context.Database
                              .SqlQuery<string>("SELECT dbo.FN_RETORNA_CONTAINER_PROCESSO(@p0)", param)
                              .FirstOrDefault();
            }
            public static string ObterCSIPorProcesso(DbContext context, int? cdProcessoReserva)
            {
                var param = new SqlParameter("@p0", cdProcessoReserva);

                return context.Database
                              .SqlQuery<string>("SELECT dbo.FN_RETORNA_CSI_PROCESSO(@p0)", param)
                              .FirstOrDefault();
            }



        }

        public class RetornoSituacao
        {
            public string tipo { get; set; }
            public string descricao { get; set; }
            public string data { get; set; }
            public _due due { get; set; }
        }

        public class _due
        {
            public string numero { get; set; }
            public string ruc { get; set; }
        }


        public class listaDocumentos
        {
            public int? CD_DOCUMENTO { get; set; }
            public string DS_URL_DOCUMENTO { get; set; }
        }



        public List<camposDUEPesquisa> retornaConsultaWebHooks()
        {

            var lstWeb = (from hist in db.LOG_NOTICACAO_DUE
                          where hist.DT_ATUALIZADO == null
                          orderby hist.DT_LOG
                          select new camposDUEPesquisa
                          {
                              CD_DUE = hist.ID_LOG,
                              DS_INCOMING = hist.DS_MENSAGEM
                          }).ToList();
            /*
            var lstWeb = (from hist in db.DUE_SITUACAO_HISTORICO
                          where hist.DT_ATUALIZADO == null
                          orderby hist.DT_SITUACAO2
                          select new camposDUEPesquisa
                          {
                              CD_DUE = hist.CD_DUE == null ? (int)hist.CD_PROCESSO : hist.CD_DUE,
                              CD_HIST_DUE = hist.CD_SITUACAO_HISTORICO,
                              NR_DUE = hist.NR_DUE,
                              NR_RUC = hist.NR_RUC,
                              IC_CONTIGENTE = hist.SG_MODO == "D" ? 0 : 1,
                              DS_INCOMING = hist.DS_RECEBIDO
                          }).ToList();
             */
            return lstWeb;

        }



        public List<camposDUEPesquisa> retornaDUEConsultaDeadLine()
        {

            //DateTime dtInicio = Convert.ToDateTime(String.Format("{0:dd/MM/yyyy}", DateTime.Now) + " 23:59:59");
            DateTime dtInicio = DateTime.Now.AddDays(1);

            var lstDUE = (from due in db.DUE
                          join sit in db.DUE_SITUACAO on due.IC_STATUS_PARA_ENVIO_TRANSMISSAO equals sit.CD_SITUACAO

                          join p in db.PROCESSOS on due.CD_PROCESSO equals p.CD_PROCESSO into leftp
                          from Orip in leftp.DefaultIfEmpty()
                          join cli in db.ENTIDADE on due.CD_EXPORTADOR equals cli.CD_ENTIDADE

                          join pr in db.PROCESSORESERVA on Orip.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                          from prOri in prLeft.DefaultIfEmpty()

                          join usut in db.USUARIO_CA on due.CD_USUARIO_TRANSMISSAO equals usut.CD_USUARIO into usutLeft
                          from usutOri in usutLeft.DefaultIfEmpty()


                          join localDespacho in db.UNIDRF on due.STR_CODIGOUNIDADERF_DESPACHO equals localDespacho.STR_CODIGOUNIDADERF into localDespachoLeft
                          from localDespachoOri in localDespachoLeft.DefaultIfEmpty()
                          join localEmbarque in db.UNIDRF on due.STR_CODIGOUNIDADERF_EMBARQUE equals localEmbarque.STR_CODIGOUNIDADERF into localEmbarqueLeft
                          from localEmbarqueOri in localEmbarqueLeft.DefaultIfEmpty()

                          join recintoDespacho in db.RECIALFA on due.CD_RECINTO_DESPACHO equals recintoDespacho.STR_CODIGORECIALFA into recintoDespachoLeft
                          from recintoDespachoOri in recintoDespachoLeft.DefaultIfEmpty()
                          join recintoEmbarque in db.RECIALFA on due.CD_RECINTO_EMBARQUE equals recintoEmbarque.STR_CODIGORECIALFA into recintoEmbarqueLeft
                          from recintoEmbarqueOri in recintoEmbarqueLeft.DefaultIfEmpty()

                          where due.CD_NUMERO_DUE != null && due.DT_CANCELADO == null && !(due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 70 || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 80
                          || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 81 || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 82 || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 83
                          || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 86) && (due.DT_EXPIRACAO_PRAZO == null) && (prOri.DT_DEAD_LINE_CONTAINER <= dtInicio)

                          select new camposDUEPesquisa
                          {
                              DT_PROCESSO = Orip.DT_ABERTURA_PROCESSO,
                              NR_PROCESSO = Orip.CD_NUMERO_PROCESSO != null ? "M-" + Orip.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + Orip.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                              DT_REGISTRO = due.DT_DUE,
                              DT_DEAD_LINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                              NR_DUE = due.CD_NUMERO_DUE,
                              NR_RUC = due.CD_NUMERO_RUC,
                              NM_USUARIO_REGISTRO = usutOri.NM_USUARIO,
                              DT_DESEMBARACO = due.DT_DESEMBARACO == null ? due.DT_DESEMBARACO : due.DT_DESEMBARACO,
                              CD_SITUACAO = due.IC_STATUS_PARA_ENVIO_TRANSMISSAO,
                              DS_SITUACAO = sit.DS_SITUACAO,
                              CD_BLOQUEIO = due.IC_BLOQUEIO,
                              CD_CONTROLE_ADM = due.IC_CONTROLE_ADM,
                              DS_TERMINAL_REDEX = recintoDespachoOri.STR_DESCRICAO,
                              DS_EVIO_REDEX = "Não",
                              DS_TERMINAL_EMBARQUE = recintoEmbarqueOri.STR_DESCRICAO,
                              DS_EVIO_EMBARQUE = "Não",
                              CD_DUE = due.CD_DUE,
                              IC_CONTIGENTE = 0

                          });



            return lstDUE.OrderBy(p => p.DT_DEAD_LINE_CARGA).ThenBy(x => x.NR_DUE).ToList();
        }

        public List<camposDUEPesquisa> retornaDUEConsulta(string nrDUE, string nrRUC)
        {
            IQueryable<camposDUEPesquisa> lstDUE = Enumerable.Empty<camposDUEPesquisa>().AsQueryable();
            IQueryable<camposDUEPesquisa> lstDUEProcesso = Enumerable.Empty<camposDUEPesquisa>().AsQueryable();

            if (nrDUE != "" || nrRUC != "")
            {
                lstDUE = (from due in db.DUE
                          join sit in db.DUE_SITUACAO on due.IC_STATUS_PARA_ENVIO_TRANSMISSAO equals sit.CD_SITUACAO

                          join p in db.PROCESSOS on due.CD_PROCESSO equals p.CD_PROCESSO into leftp
                          from Orip in leftp.DefaultIfEmpty()
                          join cli in db.ENTIDADE on due.CD_EXPORTADOR equals cli.CD_ENTIDADE

                          join pr in db.PROCESSORESERVA on Orip.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                          from prOri in prLeft.DefaultIfEmpty()

                          join usut in db.USUARIO_CA on due.CD_USUARIO_TRANSMISSAO equals usut.CD_USUARIO into usutLeft
                          from usutOri in usutLeft.DefaultIfEmpty()


                          join localDespacho in db.UNIDRF on due.STR_CODIGOUNIDADERF_DESPACHO equals localDespacho.STR_CODIGOUNIDADERF into localDespachoLeft
                          from localDespachoOri in localDespachoLeft.DefaultIfEmpty()
                          join localEmbarque in db.UNIDRF on due.STR_CODIGOUNIDADERF_EMBARQUE equals localEmbarque.STR_CODIGOUNIDADERF into localEmbarqueLeft
                          from localEmbarqueOri in localEmbarqueLeft.DefaultIfEmpty()

                          join recintoDespacho in db.RECIALFA on due.CD_RECINTO_DESPACHO equals recintoDespacho.STR_CODIGORECIALFA into recintoDespachoLeft
                          from recintoDespachoOri in recintoDespachoLeft.DefaultIfEmpty()
                          join recintoEmbarque in db.RECIALFA on due.CD_RECINTO_EMBARQUE equals recintoEmbarque.STR_CODIGORECIALFA into recintoEmbarqueLeft
                          from recintoEmbarqueOri in recintoEmbarqueLeft.DefaultIfEmpty()

                          where due.CD_NUMERO_DUE != null && due.DT_CANCELADO == null
                          select new camposDUEPesquisa
                          {
                              DT_PROCESSO = Orip.DT_ABERTURA_PROCESSO,
                              NR_PROCESSO = Orip.CD_NUMERO_PROCESSO != null ? "M-" + Orip.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + Orip.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                              DT_REGISTRO = due.DT_DUE,
                              DT_DEAD_LINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                              NR_DUE = due.CD_NUMERO_DUE,
                              NR_RUC = due.CD_NUMERO_RUC,
                              NM_USUARIO_REGISTRO = usutOri.NM_USUARIO,
                              DT_DESEMBARACO = due.DT_DESEMBARACO == null ? due.DT_DESEMBARACO : due.DT_DESEMBARACO,
                              CD_SITUACAO = due.IC_STATUS_PARA_ENVIO_TRANSMISSAO,
                              DS_SITUACAO = sit.DS_SITUACAO,
                              CD_BLOQUEIO = due.IC_BLOQUEIO,
                              CD_CONTROLE_ADM = due.IC_CONTROLE_ADM,
                              DS_TERMINAL_REDEX = recintoDespachoOri.STR_DESCRICAO,
                              DS_EVIO_REDEX = "Não",
                              DS_TERMINAL_EMBARQUE = recintoEmbarqueOri.STR_DESCRICAO,
                              DS_EVIO_EMBARQUE = "Não",
                              CD_DUE = due.CD_DUE,
                              IC_CONTIGENTE = 0



                          });

                if ((nrDUE != null && nrDUE != "") || (nrRUC != null && nrRUC != ""))
                {
                    if (nrDUE != null && nrDUE != "")
                    {

                        lstDUE = lstDUE.Where(x => x.NR_DUE == nrDUE);

                    }
                    if (nrRUC != null && nrRUC != "")
                    {

                        lstDUE = lstDUE.Where(x => x.NR_RUC == nrRUC);

                    }
                }
            }
            else
            {
                lstDUE = (from due in db.DUE
                          join sit in db.DUE_SITUACAO on due.IC_STATUS_PARA_ENVIO_TRANSMISSAO equals sit.CD_SITUACAO

                          join p in db.PROCESSOS on due.CD_PROCESSO equals p.CD_PROCESSO into leftp
                          from Orip in leftp.DefaultIfEmpty()
                          join cli in db.ENTIDADE on due.CD_EXPORTADOR equals cli.CD_ENTIDADE

                          join pr in db.PROCESSORESERVA on Orip.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                          from prOri in prLeft.DefaultIfEmpty()

                          join usut in db.USUARIO_CA on due.CD_USUARIO_TRANSMISSAO equals usut.CD_USUARIO into usutLeft
                          from usutOri in usutLeft.DefaultIfEmpty()


                          join localDespacho in db.UNIDRF on due.STR_CODIGOUNIDADERF_DESPACHO equals localDespacho.STR_CODIGOUNIDADERF into localDespachoLeft
                          from localDespachoOri in localDespachoLeft.DefaultIfEmpty()
                          join localEmbarque in db.UNIDRF on due.STR_CODIGOUNIDADERF_EMBARQUE equals localEmbarque.STR_CODIGOUNIDADERF into localEmbarqueLeft
                          from localEmbarqueOri in localEmbarqueLeft.DefaultIfEmpty()

                          join recintoDespacho in db.RECIALFA on due.CD_RECINTO_DESPACHO equals recintoDespacho.STR_CODIGORECIALFA into recintoDespachoLeft
                          from recintoDespachoOri in recintoDespachoLeft.DefaultIfEmpty()
                          join recintoEmbarque in db.RECIALFA on due.CD_RECINTO_EMBARQUE equals recintoEmbarque.STR_CODIGORECIALFA into recintoEmbarqueLeft
                          from recintoEmbarqueOri in recintoEmbarqueLeft.DefaultIfEmpty()

                          where due.CD_NUMERO_DUE != null && due.DT_CANCELADO == null && !(due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 70

                              || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 80
                              || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 81 || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 82 || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 83 || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 83
                              || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 86) //&& (due.DT_EXPIRACAO_PRAZO == null)

                          select new camposDUEPesquisa
                          {
                              DT_PROCESSO = Orip.DT_ABERTURA_PROCESSO,
                              NR_PROCESSO = Orip.CD_NUMERO_PROCESSO != null ? "M-" + Orip.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + Orip.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                              DT_REGISTRO = due.DT_DUE,
                              DT_DEAD_LINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                              NR_DUE = due.CD_NUMERO_DUE,
                              NR_RUC = due.CD_NUMERO_RUC,
                              NM_USUARIO_REGISTRO = usutOri.NM_USUARIO,
                              DT_DESEMBARACO = due.DT_DESEMBARACO == null ? due.DT_DESEMBARACO : due.DT_DESEMBARACO,
                              CD_SITUACAO = due.IC_STATUS_PARA_ENVIO_TRANSMISSAO,
                              DS_SITUACAO = sit.DS_SITUACAO,
                              CD_BLOQUEIO = due.IC_BLOQUEIO,
                              CD_CONTROLE_ADM = due.IC_CONTROLE_ADM,
                              DS_TERMINAL_REDEX = recintoDespachoOri.STR_DESCRICAO,
                              DS_EVIO_REDEX = "Não",
                              DS_TERMINAL_EMBARQUE = recintoEmbarqueOri.STR_DESCRICAO,
                              DS_EVIO_EMBARQUE = "Não",
                              CD_DUE = due.CD_DUE,
                              IC_CONTIGENTE = 0



                          });

            }

            lstDUEProcesso = (from p in db.PROCESSOS
                              join sit in db.DUE_SITUACAO on p.IC_STATUS_DUE equals sit.CD_SITUACAO
                              join cli in db.ENTIDADE on p.CD_CLIENTE equals cli.CD_ENTIDADE

                              join pr in db.PROCESSORESERVA on p.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                              from prOri in prLeft.DefaultIfEmpty()

                              join usut in db.USUARIO_CA on p.CD_USUARIO equals usut.CD_USUARIO into usutLeft
                              from usutOri in usutLeft.DefaultIfEmpty()

                              where p.NR_DUE != null && p.DT_CANCELAMENTO == null && !(p.IC_STATUS_DUE == 70 || p.IC_STATUS_DUE == 80
                                || p.IC_STATUS_DUE == 82 || p.IC_STATUS_DUE == 83 || p.IC_STATUS_DUE == 83
                                || p.IC_STATUS_DUE == 86 || (p.IC_STATUS_DUE == 40 && p.IC_BLOQUEIO_DUE == 2)) && (p.DT_EXPIRACAO_PRAZO == null)

                              select new camposDUEPesquisa
                              {
                                  DT_PROCESSO = p.DT_ABERTURA_PROCESSO,
                                  NR_PROCESSO = p.CD_NUMERO_PROCESSO != null ? "M-" + p.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + p.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                                  DT_REGISTRO = p.DT_REGISTRO_DUE,
                                  DT_DEAD_LINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                                  NR_DUE = p.NR_DUE,
                                  NR_RUC = p.NR_RUC,
                                  NM_USUARIO_REGISTRO = usutOri.NM_USUARIO,
                                  DT_DESEMBARACO = p.DT_DESEMBARACO_DUE == null ? p.DT_DESEMBARACO_DUE : p.DT_DESEMBARACO_DUE,
                                  CD_SITUACAO = p.IC_STATUS_DUE,
                                  DS_SITUACAO = sit.DS_SITUACAO,
                                  CD_BLOQUEIO = p.IC_BLOQUEIO_DUE,
                                  CD_CONTROLE_ADM = p.IC_CONTROLE_ADM_DUE,
                                  DS_TERMINAL_REDEX = "",
                                  DS_EVIO_REDEX = "Não",
                                  DS_TERMINAL_EMBARQUE = "",
                                  DS_EVIO_EMBARQUE = "Não",
                                  CD_DUE = p.CD_PROCESSO,
                                  IC_CONTIGENTE = 1



                              });

            if ((nrDUE != null && nrDUE != "") || (nrRUC != null && nrRUC != ""))
            {
                if (nrDUE != null && nrDUE != "")
                {

                    lstDUEProcesso = lstDUEProcesso.Where(x => x.NR_DUE == nrDUE);

                }
                if (nrRUC != null && nrRUC != "")
                {

                    lstDUEProcesso = lstDUEProcesso.Where(x => x.NR_RUC == nrRUC);

                }
            }

            lstDUE = lstDUE.Union(lstDUEProcesso);
            return lstDUE.OrderBy(p => p.DT_DEAD_LINE_CARGA).ThenBy(x => x.NR_DUE).ToList();
            //return lstDUEProcesso.OrderBy(p => p.DT_DEAD_LINE_CARGA).ThenBy(x => x.NR_DUE).ToList();
        }

        public List<camposDUEPesquisa> retornaDUEConsultaAverbacao()
        {
            IQueryable<camposDUEPesquisa> lstDUE = Enumerable.Empty<camposDUEPesquisa>().AsQueryable();
            IQueryable<camposDUEPesquisa> lstDUEProcesso = Enumerable.Empty<camposDUEPesquisa>().AsQueryable();
            DateTime dtStart = DateTime.Now.AddDays(-30);
            lstDUE = (from due in db.DUE
                      join sit in db.DUE_SITUACAO on due.IC_STATUS_PARA_ENVIO_TRANSMISSAO equals sit.CD_SITUACAO

                      join p in db.PROCESSOS on due.CD_PROCESSO equals p.CD_PROCESSO into leftp
                      from Orip in leftp.DefaultIfEmpty()
                      join cli in db.ENTIDADE on due.CD_EXPORTADOR equals cli.CD_ENTIDADE

                      join pr in db.PROCESSORESERVA on Orip.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                      from prOri in prLeft.DefaultIfEmpty()

                      join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                      from resOri in resLeft.DefaultIfEmpty()
                      join vi in db.VIAGEMARMADOR on resOri.CD_VIAGEM_ARMADOR equals vi.CD_VIAGEM_ARMADOR into viLeft
                      from viOri in viLeft.DefaultIfEmpty()

                      join usut in db.USUARIO_CA on due.CD_USUARIO_TRANSMISSAO equals usut.CD_USUARIO into usutLeft
                      from usutOri in usutLeft.DefaultIfEmpty()


                      join localDespacho in db.UNIDRF on due.STR_CODIGOUNIDADERF_DESPACHO equals localDespacho.STR_CODIGOUNIDADERF into localDespachoLeft
                      from localDespachoOri in localDespachoLeft.DefaultIfEmpty()
                      join localEmbarque in db.UNIDRF on due.STR_CODIGOUNIDADERF_EMBARQUE equals localEmbarque.STR_CODIGOUNIDADERF into localEmbarqueLeft
                      from localEmbarqueOri in localEmbarqueLeft.DefaultIfEmpty()

                      join recintoDespacho in db.RECIALFA on due.CD_RECINTO_DESPACHO equals recintoDespacho.STR_CODIGORECIALFA into recintoDespachoLeft
                      from recintoDespachoOri in recintoDespachoLeft.DefaultIfEmpty()
                      join recintoEmbarque in db.RECIALFA on due.CD_RECINTO_EMBARQUE equals recintoEmbarque.STR_CODIGORECIALFA into recintoEmbarqueLeft
                      from recintoEmbarqueOri in recintoEmbarqueLeft.DefaultIfEmpty()

                      where due.CD_NUMERO_DUE != null && due.DT_CANCELADO == null && !(due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 70 || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 80
                      || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 81 || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 82 || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 83
                      || due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 86) && (due.DT_EXPIRACAO_PRAZO == null) && (due.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 40) //&&
                      && due.DT_TRANSMISSAO <= dtStart
                      //(viOri.DT_DESATRACACAO != null)

                      select new camposDUEPesquisa
                      {
                          DT_PROCESSO = Orip.DT_ABERTURA_PROCESSO,
                          NR_PROCESSO = Orip.CD_NUMERO_PROCESSO != null ? "M-" + Orip.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + Orip.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                          DT_REGISTRO = due.DT_DUE,
                          DT_DEAD_LINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                          NR_DUE = due.CD_NUMERO_DUE,
                          NR_RUC = due.CD_NUMERO_RUC,
                          NM_USUARIO_REGISTRO = usutOri.NM_USUARIO,
                          DT_DESEMBARACO = due.DT_DESEMBARACO == null ? due.DT_DESEMBARACO : due.DT_DESEMBARACO,
                          CD_SITUACAO = due.IC_STATUS_PARA_ENVIO_TRANSMISSAO,
                          DS_SITUACAO = sit.DS_SITUACAO,
                          CD_BLOQUEIO = due.IC_BLOQUEIO,
                          CD_CONTROLE_ADM = due.IC_CONTROLE_ADM,
                          DS_TERMINAL_REDEX = recintoDespachoOri.STR_DESCRICAO,
                          DS_EVIO_REDEX = "Não",
                          DS_TERMINAL_EMBARQUE = recintoEmbarqueOri.STR_DESCRICAO,
                          DS_EVIO_EMBARQUE = "Não",
                          CD_DUE = due.CD_DUE,
                          IC_CONTIGENTE = 0




                      });

            lstDUEProcesso = (from p in db.PROCESSOS
                              join sit in db.DUE_SITUACAO on p.IC_STATUS_DUE equals sit.CD_SITUACAO
                              join cli in db.ENTIDADE on p.CD_CLIENTE equals cli.CD_ENTIDADE

                              join pr in db.PROCESSORESERVA on p.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                              from prOri in prLeft.DefaultIfEmpty()

                              join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                              from resOri in resLeft.DefaultIfEmpty()
                              join vi in db.VIAGEMARMADOR on resOri.CD_VIAGEM_ARMADOR equals vi.CD_VIAGEM_ARMADOR into viLeft
                              from viOri in viLeft.DefaultIfEmpty()

                              join usut in db.USUARIO_CA on p.CD_USUARIO equals usut.CD_USUARIO into usutLeft
                              from usutOri in usutLeft.DefaultIfEmpty()

                              where p.NR_DUE != null && p.DT_CANCELAMENTO == null && !(p.IC_STATUS_DUE == 70 || p.IC_STATUS_DUE == 80
                                || p.IC_STATUS_DUE == 82 || p.IC_STATUS_DUE == 83 || p.IC_STATUS_DUE == 83
                                || p.IC_STATUS_DUE == 86) && (p.DT_EXPIRACAO_PRAZO == null) && (p.IC_STATUS_DUE == 40 && p.IC_BLOQUEIO_DUE == 2) //&&
                              //(viOri.DT_DESATRACACAO != null)

                              select new camposDUEPesquisa
                              {
                                  DT_PROCESSO = p.DT_ABERTURA_PROCESSO,
                                  NR_PROCESSO = p.CD_NUMERO_PROCESSO != null ? "M-" + p.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + p.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                                  DT_REGISTRO = p.DT_REGISTRO_DUE,
                                  DT_DEAD_LINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                                  NR_DUE = p.NR_DUE,
                                  NR_RUC = p.NR_RUC,
                                  NM_USUARIO_REGISTRO = usutOri.NM_USUARIO,
                                  DT_DESEMBARACO = p.DT_DESEMBARACO_DUE == null ? p.DT_DESEMBARACO_DUE : p.DT_DESEMBARACO_DUE,
                                  CD_SITUACAO = p.IC_STATUS_DUE,
                                  DS_SITUACAO = sit.DS_SITUACAO,
                                  CD_BLOQUEIO = p.IC_BLOQUEIO_DUE,
                                  CD_CONTROLE_ADM = p.IC_CONTROLE_ADM_DUE,
                                  DS_TERMINAL_REDEX = "",
                                  DS_EVIO_REDEX = "Não",
                                  DS_TERMINAL_EMBARQUE = "",
                                  DS_EVIO_EMBARQUE = "Não",
                                  CD_DUE = p.CD_PROCESSO,
                                  IC_CONTIGENTE = 1
                              });

            lstDUE = lstDUE.Union(lstDUEProcesso);
            //List<camposDUE> lista = lstDUE.OrderBy(p => p.DT_DEADLINE_CARGA).ThenBy(x => x.CD_NUMERO_DUE).ToList();
            return lstDUE.OrderBy(p => p.DT_DEAD_LINE_CARGA).ThenBy(x => x.NR_DUE).ToList();
        }



        public camposDUE retornaDUELote(int idDUe)
        {
            var lstDUE = (from due in db.DUE
                          join pl in db.PROCESSO_LOTE on due.CD_DUE equals pl.CD_DUE into leftpl
                          from Oripl in leftpl.DefaultIfEmpty()

                          join p in db.PROCESSOS on Oripl.CD_PROCESSO_FILHO equals p.CD_PROCESSO into leftp
                          from Orip in leftp.DefaultIfEmpty()

                          join cli in db.ENTIDADE on due.CD_EXPORTADOR equals cli.CD_ENTIDADE

                          join ge in db.GRUPOCLI_ENTIDADE on cli.CD_ENTIDADE equals ge.CD_ENTIDADE into geLeft
                          from geOri in geLeft.DefaultIfEmpty()

                          join g in db.GRUPOCLI on geOri.CD_GRUPOCLI equals g.CD_GRUPOCLI into gLeft
                          from gOri in gLeft.DefaultIfEmpty()

                          join usu in db.USUARIO_CA on due.CD_USUARIO_DUE equals usu.CD_USUARIO into usuLeft
                          from usuOri in usuLeft.DefaultIfEmpty()

                          join usut in db.USUARIO_CA on due.CD_USUARIO_TRANSMISSAO equals usut.CD_USUARIO into usutLeft
                          from usutOri in usutLeft.DefaultIfEmpty()

                          join usuR in db.USUARIO_CA on due.CD_USUARIO_RETIRICAR equals usuR.CD_USUARIO into usuRLeft
                          from usuROri in usuRLeft.DefaultIfEmpty()

                          join pr in db.PROCESSORESERVA on Orip.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                          from prOri in prLeft.DefaultIfEmpty()

                          join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                          from resOri in resLeft.DefaultIfEmpty()

                          join portolocal in db.LOCAIS on resOri.CD_PORTO_ORIGEM equals portolocal.CD_LOCAL into portolocalLeft
                          from portolocalOri in portolocalLeft.DefaultIfEmpty()

                          join via in db.VIAGEMARMADOR on resOri.CD_VIAGEM_ARMADOR equals via.CD_VIAGEM_ARMADOR into viaLeft
                          from viaOri in viaLeft.DefaultIfEmpty()

                          join arm in db.ENTIDADE on viaOri.CD_ARMADOR equals arm.CD_ENTIDADE into armLeft
                          from armOri in armLeft.DefaultIfEmpty()

                          join term in db.ENTIDADE on viaOri.CD_TERMINAL_ATRACACAO equals term.CD_ENTIDADE into termLeft
                          from termOri in termLeft.DefaultIfEmpty()


                          join viagem in db.VIAGEM on viaOri.CD_VIAGEM equals viagem.CD_VIAGEM into viagemLeft
                          from viagemOri in viagemLeft.DefaultIfEmpty()

                          join nav in db.NAVIOS on viagemOri.CD_NAVIO equals nav.CD_NAVIO into navLeft
                          from navOri in navLeft.DefaultIfEmpty()

                          join localDespacho in db.UNIDRF on due.STR_CODIGOUNIDADERF_DESPACHO equals localDespacho.STR_CODIGOUNIDADERF into localDespachoLeft
                          from localDespachoOri in localDespachoLeft.DefaultIfEmpty()

                          join localEmbarque in db.UNIDRF on due.STR_CODIGOUNIDADERF_EMBARQUE equals localEmbarque.STR_CODIGOUNIDADERF into localEmbarqueLeft
                          from localEmbarqueOri in localEmbarqueLeft.DefaultIfEmpty()

                          join recintoDespacho in db.RECIALFA on due.CD_RECINTO_DESPACHO equals recintoDespacho.STR_CODIGORECIALFA into recintoDespachoLeft
                          from recintoDespachoOri in recintoDespachoLeft.DefaultIfEmpty()

                          join recintoEmbarque in db.RECIALFA on due.CD_RECINTO_EMBARQUE equals recintoEmbarque.STR_CODIGORECIALFA into recintoEmbarqueLeft
                          from recintoEmbarqueOri in recintoEmbarqueLeft.DefaultIfEmpty()

                          join formaExport in db.FORMA_EXPORTACAO_DUE on due.CD_FORMA_EXPORTACAO equals formaExport.CD_FORMA_EXPORTACAO


                          //join termRedex in db.ENTIDADE on prcOri.CD_TERMINAL_REDEX == null ? 0 : prcOri.CD_TERMINAL_REDEX equals termRedex.CD_ENTIDADE into termRedexLeft
                          //from termRedex in termRedexLeft.DefaultIfEmpty()
                          //join termEmb in db.ENTIDADE on vaOri.CD_TERMINAL_ATRACACAO == null ? 0 : vaOri.CD_TERMINAL_ATRACACAO equals termEmb.CD_ENTIDADE into termEmbLeft
                          //from termEmbOri in termEmbLeft.DefaultIfEmpty()

                          where due.CD_DUE == idDUe && (gOri.SG_ANALISTA == false || gOri.SG_ANALISTA == null)

                          select new camposDUE
                          {

                              CD_DUE = due.CD_DUE,
                              CD_PROCESSO = due.CD_PROCESSO,
                              CD_PROCESSORESERVA = prOri.CD_PROCESSORESERVA,
                              CD_RESERVA = resOri.CD_RESERVA,
                              NR_PROCESSO = Orip.CD_NUMERO_PROCESSO != null ? "M-" + Orip.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + Orip.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                              CD_GRUPOCLI = gOri.CD_GRUPOCLI,
                              SG_TIPO_DUE = due.SG_TIPO_DUE,
                              CD_NAVIO = navOri.CD_NAVIO,
                              NR_CHAVE_ACESSO = due.CD_CHAVE_ACESSO,
                              DS_NAVIO = navOri.NM_NAVIO,
                              DS_REFERENCIA = Orip.DS_REFERENCIA_CLIENTE,
                              DT_DEADLINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                              DT_ETA = viagemOri.DT_ETA,
                              DT_DEADLINE_DRAFT = prOri.DT_DEAD_LINE_DRAFT,

                              DS_TERMINAL_ATRACACAO = termOri.NM_FANTASIA_MINERVA != null ? termOri.NM_FANTASIA_MINERVA : termOri.NM_FANTASIA_ENTIDADE,
                              DS_BOOKING = resOri.CD_NUMERO_RESERVA,

                              DS_ARMADOR = armOri.NM_FANTASIA_ENTIDADE,
                              CD_NUMERO_DUE = due.CD_NUMERO_DUE,
                              CD_NUMERO_RUC = due.CD_NUMERO_RUC,
                              DT_DUE = due.DT_DUE,
                              DT_TRANSMISSAO = due.DT_TRANSMISSAO,
                              CD_USUARIO_DUE = due.CD_USUARIO_DUE,
                              CD_USUARIO_TRANSMISSAO = due.CD_USUARIO_TRANSMISSAO,
                              DT_DESEMBARACO = due.DT_DESEMBARACO == null ? due.DT_DESEMBARACO : due.DT_DESEMBARACO,
                              NR_CONTAINER = Orip.CD_PROCESSO != null ? FN_RETORNA_CONTAINER_PROCESSO(Orip.CD_PROCESSO) : "",
                              STR_CODIGOMOEDA = due.STR_CODIGOMOEDA,
                              DS_SITUACAO = due.DS_SITUACAO,
                              CD_EXPORTADOR = due.CD_EXPORTADOR,
                              DS_EXPORTADOR = cli.NM_FANTASIA_ENTIDADE,
                              NR_CNPJ = cli.CD_CNPJ_ENTIDADE,
                              CD_FORMA_EXPORTACAO = due.CD_FORMA_EXPORTACAO,
                              NM_FORMA_EXPORTACAO = formaExport.DS_FORMA_EXPORTACAO,
                              STR_CODIGOUNIDADERF_DESPACHO = due.STR_CODIGOUNIDADERF_DESPACHO,
                              CD_RECINTO_DESPACHO = due.CD_RECINTO_DESPACHO,
                              IC_RECINTO_ADUANEIRO_DESPACHO = due.IC_RECINTO_ADUANEIRO_DESPACHO,

                              STR_CODIGOUNIDADERF_EMBARQUE = due.STR_CODIGOUNIDADERF_EMBARQUE,
                              CD_RECINTO_EMBARQUE = due.CD_RECINTO_EMBARQUE,

                              IC_RECINTO_ADUANEIRO_EMBARQUE = due.IC_RECINTO_ADUANEIRO_EMBARQUE,
                              IC_EMBUTIDO = due.SG_FRETE_INTERNACIONAL_EMBUTIDO,
                              DS_REFERENCIA_ENDERECO = due.DS_REFERENCIA_ENDERECO,
                              DS_INFORMACOES_COMPLEMENTARES = due.DS_INFORMACOES_COMPLEMENTARES,
                              CD_VIA_TRANSPORTE_ESPECIAL = due.CD_VIA_TRANSPORTE_ESPECIAL,
                              VL_FRETE_INTERNACIONAL = due.VL_FRETE_INTERNACIONAL,

                              VL_DESCONTO = due.VL_DESCONTO,
                              IC_STATUS_PARA_ENVIO_TRANSMISSAO = due.IC_STATUS_PARA_ENVIO_TRANSMISSAO,
                              SG_FRETE_INTERNACIONAL_EMBUTIDO = due.SG_FRETE_INTERNACIONAL_EMBUTIDO,
                              SG_SEGURO_INTERNACIONAL_EMBUTIDO = due.SG_SEGURO_INTERNACIONAL_EMBUTIDO,
                              VL_SEGURO = due.VL_SEGURO,
                              NM_DESPACHO = localDespachoOri.STR_CODIGOUNIDADERF + " - " + localDespachoOri.STR_NOMEUNIDADERF,
                              NM_EMBARQUE = localEmbarqueOri.STR_CODIGOUNIDADERF + " - " + localEmbarqueOri.STR_NOMEUNIDADERF,
                              NM_RECINTO_DESPACHO = recintoDespachoOri.STR_CODIGORECIALFA + " - " + recintoDespachoOri.STR_DESCRICAO,
                              NM_RECINTO_EMBARQUE = recintoEmbarqueOri.STR_CODIGORECIALFA + " - " + recintoEmbarqueOri.STR_DESCRICAO,
                              NM_USUARIO = usuOri.NM_USUARIO,
                              NM_USUARIO_TRANSMISSAO = usutOri.NM_USUARIO,
                              NM_USUARIO_RETIFICACAO = usuROri.NM_USUARIO,
                              DS_ARQUIVO_XML = due.DS_ARQUIVO_XML,
                              DT_DEPOSITO_REDEX = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA && prc.DT_REDEX != null select new { prc.DT_REDEX }).FirstOrDefault().DT_REDEX,
                              DT_DEPOSITO_TERMINAL_EMBARQUE = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA && prc.DT_DEPOSITO_TERM_EMBARQUE != null select new { prc.DT_DEPOSITO_TERM_EMBARQUE }).FirstOrDefault().DT_DEPOSITO_TERM_EMBARQUE,
                              DS_EMAIL_RECINTO_DESPACHO = recintoDespachoOri.DS_EMAIL_RECINTO,
                              DS_EMAIL_RECINTO_EMBARQUE = recintoEmbarqueOri.DS_EMAIL_RECINTO,
                              DT_CANAL_VERMELHO = due.DT_CANAL_VERMELHO,
                              DS_ORIGEM = portolocalOri.NM_CIDADE,
                              CD_ORIGEM = portolocalOri.CD_LOCAL,
                              CD_RECINTO_EMBARQUE_ENTIDADE = recintoEmbarqueOri.CD_ENTIDADE,
                              CD_RECINTO_EMBARQUE_PROCESSO = viaOri.CD_TERMINAL_ATRACACAO,
                              DT_SAIDA_NAVIO = viaOri.DT_DESATRACACAO,
                              DT_AVERBADO = due.DT_ABERBADO,
                              NM_TERMINAL_REDEX = (from prc in db.PROCESSORESERVACONTAINER join ex in db.ENTIDADE on prc.CD_TERMINAL_REDEX equals ex.CD_ENTIDADE where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { ex.NM_FANTASIA_ENTIDADE }).FirstOrDefault().NM_FANTASIA_ENTIDADE,
                              DT_CRIACAO_BL = (from ev in db.PROCESSOEVENTO where Orip.CD_PROCESSO == ev.CD_PROCESSO && (ev.CD_EVENTO == 24 || ev.CD_EVENTO == 25 || ev.CD_EVENTO == 26 || ev.CD_EVENTO == 46) select ev.DT_PROCESSOEVENTO).FirstOrDefault(),


                              DS_TERMINAL_ATRACACAO_MINERVA = termOri.NM_FANTASIA_MINERVA,
                              DT_TERMINAL_REDEX = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_REDEX }).FirstOrDefault().DT_REDEX,
                              DT_EMBARQUE = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_EMBARQUE }).FirstOrDefault().DT_EMBARQUE,
                              DT_TERMINAL_ATRACACAO = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_DEPOSITO_TERM_EMBARQUE }).FirstOrDefault().DT_DEPOSITO_TERM_EMBARQUE,

                              DT_CHEGADA_CSI = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_CHEGADA_CSI }).FirstOrDefault().DT_CHEGADA_CSI,
                              DT_ENVIO_DOCS = Orip.DT_ENVIO_DOCS,
                              DS_ENVIO_DOCS = Orip.DS_ENVIO_DOCUMENTO,

                              DT_ENVIO_COURRIER = Orip.DT_ENVIO_COURIER,
                              DS_COURRIER = Orip.DS_COUREIR,
                              NR_COURRIER = Orip.NR_RASTREIO,
                              NR_BL = Orip.CD_NUMERO_BL_REAL,
                              //NR_CSI = FN_RETORNA_CSI_PROCESSO(prOri.CD_PROCESSORESERVA)

                          }).FirstOrDefault();


            //List<camposDUE> lista = lstDUE.OrderBy(p => p.DT_DEADLINE_CARGA).ThenBy(x => x.CD_NUMERO_DUE).ToList();
            return lstDUE;
        }

        public List<camposDUE> retornaDUE(int idDUe, int icContigente)
        {
            if (icContigente == 0)
            {
                var lstDUE = (from due in db.DUE

                              join p in db.PROCESSOS on due.CD_PROCESSO equals p.CD_PROCESSO into leftp
                              from Orip in leftp.DefaultIfEmpty()

                              join cli in db.ENTIDADE on due.CD_EXPORTADOR equals cli.CD_ENTIDADE

                              join ge in db.GRUPOCLI_ENTIDADE on cli.CD_ENTIDADE equals ge.CD_ENTIDADE into geLeft
                              from geOri in geLeft.DefaultIfEmpty()

                              join g in db.GRUPOCLI on geOri.CD_GRUPOCLI equals g.CD_GRUPOCLI into gLeft
                              from gOri in gLeft.DefaultIfEmpty()

                              join usu in db.USUARIO_CA on due.CD_USUARIO_DUE equals usu.CD_USUARIO into usuLeft
                              from usuOri in usuLeft.DefaultIfEmpty()

                              join usut in db.USUARIO_CA on due.CD_USUARIO_TRANSMISSAO equals usut.CD_USUARIO into usutLeft
                              from usutOri in usutLeft.DefaultIfEmpty()

                              join usuR in db.USUARIO_CA on due.CD_USUARIO_RETIRICAR equals usuR.CD_USUARIO into usuRLeft
                              from usuROri in usuRLeft.DefaultIfEmpty()

                              join pr in db.PROCESSORESERVA on Orip.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                              from prOri in prLeft.DefaultIfEmpty()

                              join prc in db.PROCESSORESERVACONTAINER on prOri.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA into prcLeft
                              from prcOri in prcLeft.DefaultIfEmpty()

                              join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                              from resOri in resLeft.DefaultIfEmpty()

                              join portolocal in db.LOCAIS on resOri.CD_PORTO_ORIGEM equals portolocal.CD_LOCAL into portolocalLeft
                              from portolocalOri in portolocalLeft.DefaultIfEmpty()

                              join via in db.VIAGEMARMADOR on resOri.CD_VIAGEM_ARMADOR equals via.CD_VIAGEM_ARMADOR into viaLeft
                              from viaOri in viaLeft.DefaultIfEmpty()

                              join arm in db.ENTIDADE on viaOri.CD_ARMADOR equals arm.CD_ENTIDADE into armLeft
                              from armOri in armLeft.DefaultIfEmpty()

                              join term in db.ENTIDADE on viaOri.CD_TERMINAL_ATRACACAO equals term.CD_ENTIDADE into termLeft
                              from termOri in termLeft.DefaultIfEmpty()


                              join viagem in db.VIAGEM on viaOri.CD_VIAGEM equals viagem.CD_VIAGEM into viagemLeft
                              from viagemOri in viagemLeft.DefaultIfEmpty()

                              join nav in db.NAVIOS on viagemOri.CD_NAVIO equals nav.CD_NAVIO into navLeft
                              from navOri in navLeft.DefaultIfEmpty()

                              join localDespacho in db.UNIDRF on due.STR_CODIGOUNIDADERF_DESPACHO equals localDespacho.STR_CODIGOUNIDADERF into localDespachoLeft
                              from localDespachoOri in localDespachoLeft.DefaultIfEmpty()

                              join localEmbarque in db.UNIDRF on due.STR_CODIGOUNIDADERF_EMBARQUE equals localEmbarque.STR_CODIGOUNIDADERF into localEmbarqueLeft
                              from localEmbarqueOri in localEmbarqueLeft.DefaultIfEmpty()

                              join recintoDespacho in db.RECIALFA on due.CD_RECINTO_DESPACHO equals recintoDespacho.STR_CODIGORECIALFA into recintoDespachoLeft
                              from recintoDespachoOri in recintoDespachoLeft.DefaultIfEmpty()

                              join recintoEmbarque in db.RECIALFA on due.CD_RECINTO_EMBARQUE equals recintoEmbarque.STR_CODIGORECIALFA into recintoEmbarqueLeft
                              from recintoEmbarqueOri in recintoEmbarqueLeft.DefaultIfEmpty()

                              join formaExport in db.FORMA_EXPORTACAO_DUE on due.CD_FORMA_EXPORTACAO equals formaExport.CD_FORMA_EXPORTACAO


                              join termRedex in db.ENTIDADE on prcOri.CD_TERMINAL_REDEX == null ? 0 : prcOri.CD_TERMINAL_REDEX equals termRedex.CD_ENTIDADE into termRedexLeft
                              from termRedex in termRedexLeft.DefaultIfEmpty()
                                  //join termEmb in db.ENTIDADE on viagemOri.CD_TERMINAL_ATRACACAO == null ? 0 : vaOri.CD_TERMINAL_ATRACACAO equals termEmb.CD_ENTIDADE into termEmbLeft
                                  //from termEmbOri in termEmbLeft.DefaultIfEmpty()

                              where due.CD_DUE == idDUe && (gOri.SG_ANALISTA == false || gOri.SG_ANALISTA == null)

                              select new camposDUE
                              {

                                  CD_DUE = due.CD_DUE,
                                  CD_PROCESSO = due.CD_PROCESSO,
                                  CD_PROCESSORESERVA = prOri.CD_PROCESSORESERVA,
                                  CD_RESERVA = resOri.CD_RESERVA,
                                  NR_PROCESSO = Orip.CD_NUMERO_PROCESSO != null ? "M-" + Orip.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + Orip.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                                  CD_GRUPOCLI = gOri.CD_GRUPOCLI,
                                  SG_TIPO_DUE = due.SG_TIPO_DUE,
                                  CD_NAVIO = navOri.CD_NAVIO,
                                  NR_CHAVE_ACESSO = due.CD_CHAVE_ACESSO,
                                  DS_NAVIO = navOri.NM_NAVIO,
                                  DS_REFERENCIA = Orip.DS_REFERENCIA_CLIENTE,
                                  DT_DEADLINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                                  DT_ETA = viagemOri.DT_ETA,
                                  DT_DEADLINE_DRAFT = prOri.DT_DEAD_LINE_DRAFT,

                                  DS_TERMINAL_ATRACACAO = termOri.NM_FANTASIA_MINERVA != null ? termOri.NM_FANTASIA_MINERVA : termOri.NM_FANTASIA_ENTIDADE,
                                  DS_BOOKING = resOri.CD_NUMERO_RESERVA,

                                  DS_ARMADOR = armOri.NM_FANTASIA_ENTIDADE,
                                  CD_NUMERO_DUE = due.CD_NUMERO_DUE,
                                  CD_NUMERO_RUC = due.CD_NUMERO_RUC,
                                  DT_DUE = due.DT_DUE,
                                  DT_TRANSMISSAO = due.DT_TRANSMISSAO,
                                  CD_USUARIO_DUE = due.CD_USUARIO_DUE,
                                  CD_USUARIO_TRANSMISSAO = due.CD_USUARIO_TRANSMISSAO,
                                  DT_DESEMBARACO = due.DT_DESEMBARACO == null ? due.DT_DESEMBARACO : due.DT_DESEMBARACO,
                                  //NR_CONTAINER = FN_RETORNA_CONTAINER_PROCESSO(Orip.CD_PROCESSO),


                                  STR_CODIGOMOEDA = due.STR_CODIGOMOEDA,
                                  DS_SITUACAO = due.DS_SITUACAO,
                                  CD_EXPORTADOR = due.CD_EXPORTADOR,
                                  DS_EXPORTADOR = cli.NM_FANTASIA_ENTIDADE,
                                  NR_CNPJ = cli.CD_CNPJ_ENTIDADE,
                                  CD_FORMA_EXPORTACAO = due.CD_FORMA_EXPORTACAO,
                                  NM_FORMA_EXPORTACAO = formaExport.DS_FORMA_EXPORTACAO,
                                  STR_CODIGOUNIDADERF_DESPACHO = due.STR_CODIGOUNIDADERF_DESPACHO,
                                  CD_RECINTO_DESPACHO = due.CD_RECINTO_DESPACHO,
                                  IC_RECINTO_ADUANEIRO_DESPACHO = due.IC_RECINTO_ADUANEIRO_DESPACHO,

                                  STR_CODIGOUNIDADERF_EMBARQUE = due.STR_CODIGOUNIDADERF_EMBARQUE,
                                  CD_RECINTO_EMBARQUE = due.CD_RECINTO_EMBARQUE,

                                  IC_RECINTO_ADUANEIRO_EMBARQUE = due.IC_RECINTO_ADUANEIRO_EMBARQUE,
                                  IC_EMBUTIDO = due.SG_FRETE_INTERNACIONAL_EMBUTIDO,
                                  DS_REFERENCIA_ENDERECO = due.DS_REFERENCIA_ENDERECO,
                                  DS_INFORMACOES_COMPLEMENTARES = due.DS_INFORMACOES_COMPLEMENTARES,
                                  CD_VIA_TRANSPORTE_ESPECIAL = due.CD_VIA_TRANSPORTE_ESPECIAL,
                                  VL_FRETE_INTERNACIONAL = due.VL_FRETE_INTERNACIONAL,

                                  VL_DESCONTO = due.VL_DESCONTO,
                                  IC_STATUS_PARA_ENVIO_TRANSMISSAO = due.IC_STATUS_PARA_ENVIO_TRANSMISSAO,
                                  SG_FRETE_INTERNACIONAL_EMBUTIDO = due.SG_FRETE_INTERNACIONAL_EMBUTIDO,
                                  SG_SEGURO_INTERNACIONAL_EMBUTIDO = due.SG_SEGURO_INTERNACIONAL_EMBUTIDO,
                                  VL_SEGURO = due.VL_SEGURO,
                                  NM_DESPACHO = localDespachoOri.STR_CODIGOUNIDADERF + " - " + localDespachoOri.STR_NOMEUNIDADERF,
                                  NM_EMBARQUE = localEmbarqueOri.STR_CODIGOUNIDADERF + " - " + localEmbarqueOri.STR_NOMEUNIDADERF,
                                  NM_RECINTO_DESPACHO = recintoDespachoOri.STR_CODIGORECIALFA + " - " + recintoDespachoOri.STR_DESCRICAO,
                                  NM_RECINTO_EMBARQUE = recintoEmbarqueOri.STR_CODIGORECIALFA + " - " + recintoEmbarqueOri.STR_DESCRICAO,
                                  NM_USUARIO = usuOri.NM_USUARIO,
                                  NM_USUARIO_TRANSMISSAO = usutOri.NM_USUARIO,
                                  NM_USUARIO_RETIFICACAO = usuROri.NM_USUARIO,
                                  DS_ARQUIVO_XML = due.DS_ARQUIVO_XML,
                                  //DT_DEPOSITO_REDEX = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA && prc.DT_REDEX != null select new { prc.DT_REDEX }).FirstOrDefault().DT_REDEX,
                                  //DT_DEPOSITO_TERMINAL_EMBARQUE = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA && prc.DT_DEPOSITO_TERM_EMBARQUE != null select new { prc.DT_DEPOSITO_TERM_EMBARQUE }).FirstOrDefault().DT_DEPOSITO_TERM_EMBARQUE,
                                  DT_DEPOSITO_REDEX = prcOri.DT_REDEX,
                                  DT_DEPOSITO_TERMINAL_EMBARQUE = prcOri.DT_DEPOSITO_TERM_EMBARQUE,

                                  DS_EMAIL_RECINTO_DESPACHO = recintoDespachoOri.DS_EMAIL_RECINTO,
                                  DS_EMAIL_RECINTO_EMBARQUE = recintoEmbarqueOri.DS_EMAIL_RECINTO,
                                  DT_CANAL_VERMELHO = due.DT_CANAL_VERMELHO,
                                  DS_ORIGEM = portolocalOri.NM_CIDADE,
                                  CD_ORIGEM = portolocalOri.CD_LOCAL,
                                  CD_RECINTO_EMBARQUE_ENTIDADE = recintoEmbarqueOri.CD_ENTIDADE,
                                  CD_RECINTO_EMBARQUE_PROCESSO = viaOri.CD_TERMINAL_ATRACACAO,
                                  DT_SAIDA_NAVIO = viaOri.DT_DESATRACACAO,
                                  DT_AVERBADO = due.DT_ABERBADO,
                                  //NM_TERMINAL_REDEX = (from prc in db.PROCESSORESERVACONTAINER join ex in db.ENTIDADE on prc.CD_TERMINAL_REDEX equals ex.CD_ENTIDADE where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { ex.NM_FANTASIA_ENTIDADE }).FirstOrDefault().NM_FANTASIA_ENTIDADE,
                                  NM_TERMINAL_REDEX = termRedex.NM_FANTASIA_MINERVA == null ? termRedex.NM_FANTASIA_ENTIDADE : termRedex.NM_FANTASIA_MINERVA,
                                  DT_CRIACAO_BL = (from ev in db.PROCESSOEVENTO where Orip.CD_PROCESSO == ev.CD_PROCESSO && (ev.CD_EVENTO == 24 || ev.CD_EVENTO == 25 || ev.CD_EVENTO == 26 || ev.CD_EVENTO == 46) select ev.DT_PROCESSOEVENTO).FirstOrDefault(),


                                  DS_TERMINAL_ATRACACAO_MINERVA = termOri.NM_FANTASIA_MINERVA,
                                  //DT_TERMINAL_REDEX = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_REDEX }).FirstOrDefault().DT_REDEX,
                                  DT_TERMINAL_REDEX = prcOri.DT_REDEX,
                                  DT_EMBARQUE = prcOri.DT_EMBARQUE,
                                  //DT_EMBARQUE = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_EMBARQUE }).FirstOrDefault().DT_EMBARQUE,
                                  DT_TERMINAL_ATRACACAO = prcOri.DT_DEPOSITO_TERM_EMBARQUE,
                                  //DT_TERMINAL_ATRACACAO = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_DEPOSITO_TERM_EMBARQUE }).FirstOrDefault().DT_DEPOSITO_TERM_EMBARQUE,

                                  DT_CHEGADA_CSI = prcOri.DT_CHEGADA_CSI,
                                  //DT_CHEGADA_CSI = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_CHEGADA_CSI }).FirstOrDefault().DT_CHEGADA_CSI,
                                  DT_ENVIO_DOCS = Orip.DT_ENVIO_DOCS,
                                  DS_ENVIO_DOCS = Orip.DS_ENVIO_DOCUMENTO,

                                  DT_ENVIO_COURRIER = Orip.DT_ENVIO_COURIER,
                                  DS_COURRIER = Orip.DS_COUREIR,
                                  NR_COURRIER = Orip.NR_RASTREIO,
                                  NR_BL = Orip.CD_NUMERO_BL_REAL,
                                  //NR_CSI = FN_RETORNA_CSI_PROCESSO(prOri.CD_PROCESSORESERVA),
                                  DT_BL_REAL = Orip.DT_ORIGINAL_BL
                              });

                string sql = lstDUE.ToString();

                var listaDue = lstDUE.ToList(); // força a execução da query aqui

                foreach (var item in listaDue)
                {
                    if (item.CD_PROCESSO.HasValue)
                    {
                        item.NR_CONTAINER = SqlHelpers.ObterContainersPorProcesso(db, item.CD_PROCESSO.Value);
                        item.NR_CSI = SqlHelpers.ObterCSIPorProcesso(db, item.CD_PROCESSORESERVA);
                    }
                }
                /*
                foreach (var item in lstDUE)
                {
                    if (item.CD_PROCESSO.HasValue)
                    {
                        item.NR_CONTAINER = SqlHelpers.ObterContainersPorProcesso(db, item.CD_PROCESSO.Value);
                        item.NR_CSI = SqlHelpers.ObterCSIPorProcesso(db, item.CD_PROCESSORESERVA);
                    }
                }*/

                //List<camposDUE> lista = lstDUE.OrderBy(p => p.DT_DEADLINE_CARGA).ThenBy(x => x.CD_NUMERO_DUE).ToList();
                return listaDue;
            }
            else
            {
                var lstDUE = (from p in db.PROCESSOS
                              join cli in db.ENTIDADE on p.CD_CLIENTE equals cli.CD_ENTIDADE
                              join pr in db.PROCESSORESERVA on p.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                              from prOri in prLeft.DefaultIfEmpty()
                              join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                              from resOri in resLeft.DefaultIfEmpty()
                              join via in db.VIAGEMARMADOR on resOri.CD_VIAGEM_ARMADOR equals via.CD_VIAGEM_ARMADOR into viaLeft
                              from viaOri in viaLeft.DefaultIfEmpty()
                              join arm in db.ENTIDADE on viaOri.CD_ARMADOR equals arm.CD_ENTIDADE into armLeft
                              from armOri in armLeft.DefaultIfEmpty()
                              join term in db.ENTIDADE on viaOri.CD_TERMINAL_ATRACACAO equals term.CD_ENTIDADE into termLeft
                              from termOri in termLeft.DefaultIfEmpty()


                              join viagem in db.VIAGEM on viaOri.CD_VIAGEM equals viagem.CD_VIAGEM into viagemLeft
                              from viagemOri in viagemLeft.DefaultIfEmpty()
                              join nav in db.NAVIOS on viagemOri.CD_NAVIO equals nav.CD_NAVIO into navLeft
                              from navOri in navLeft.DefaultIfEmpty()
                              where p.CD_PROCESSO == idDUe
                              select new camposDUE
                              {


                                  CD_PROCESSO = p.CD_PROCESSO,
                                  CD_PROCESSORESERVA = prOri.CD_PROCESSORESERVA,
                                  NR_PROCESSO = p.CD_NUMERO_PROCESSO != null ? "M-" + p.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + p.CD_NUMERO_PROCESSO.Substring(0, 2) : "",

                                  CD_NAVIO = navOri.CD_NAVIO,

                                  DS_NAVIO = navOri.NM_NAVIO,
                                  DS_REFERENCIA = p.DS_REFERENCIA_CLIENTE,
                                  DT_DEADLINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                                  DT_ETA = viagemOri.DT_ETA,
                                  DT_DEADLINE_DRAFT = prOri.DT_DEAD_LINE_DRAFT,

                                  DS_TERMINAL_ATRACACAO = termOri.NM_FANTASIA_ENTIDADE,
                                  DS_BOOKING = resOri.CD_NUMERO_RESERVA,

                                  DS_ARMADOR = armOri.NM_FANTASIA_ENTIDADE,
                                  CD_NUMERO_DUE = p.NR_DUE,
                                  CD_NUMERO_RUC = p.CD_RUC,
                                  DT_DUE = p.DT_REGISTRO_DUE,
                                  DT_DESEMBARACO = p.DT_DESEMBARACO_DUE == null ? p.DT_DESEMBARACO_DUE : p.DT_DESEMBARACO_DUE,
                                  //NR_CONTAINER = FN_RETORNA_CONTAINER_PROCESSO(p.CD_PROCESSO),


                                  CD_EXPORTADOR = p.CD_CLIENTE,
                                  DS_EXPORTADOR = cli.NM_FANTASIA_ENTIDADE,
                                  NR_CNPJ = cli.CD_CNPJ_ENTIDADE,

                                  DT_DEPOSITO_REDEX = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA && prc.DT_REDEX != null select new { prc.DT_REDEX }).FirstOrDefault().DT_REDEX,
                                  DT_DEPOSITO_TERMINAL_EMBARQUE = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA && prc.DT_DEPOSITO_TERM_EMBARQUE != null select new { prc.DT_DEPOSITO_TERM_EMBARQUE }).FirstOrDefault().DT_DEPOSITO_TERM_EMBARQUE,
                                  DT_CANAL_VERMELHO = p.DT_CANAL_VERMELHO,
                                  DT_SAIDA_NAVIO = viaOri.DT_DESATRACACAO,
                                  DT_AVERBADO = p.DT_AVERBADO,
                                  NM_TERMINAL_REDEX = (from prc in db.PROCESSORESERVACONTAINER join ex in db.ENTIDADE on prc.CD_TERMINAL_REDEX equals ex.CD_ENTIDADE where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { ex.NM_FANTASIA_ENTIDADE }).FirstOrDefault().NM_FANTASIA_ENTIDADE,
                                  DT_CRIACAO_BL = (from ev in db.PROCESSOEVENTO where p.CD_PROCESSO == ev.CD_PROCESSO && (ev.CD_EVENTO == 24 || ev.CD_EVENTO == 25 || ev.CD_EVENTO == 26 || ev.CD_EVENTO == 46) select ev.DT_PROCESSOEVENTO).FirstOrDefault(),
                                  DT_BL_REAL = p.DT_BL_REAL
                              }).ToList();

                //List<camposDUE> lista = lstDUE.OrderBy(p => p.DT_DEADLINE_CARGA).ThenBy(x => x.CD_NUMERO_DUE).ToList();


                foreach (var item in lstDUE)
                {
                    if (item.CD_PROCESSO.HasValue)
                    {
                        item.NR_CONTAINER = SqlHelpers.ObterContainersPorProcesso(db, item.CD_PROCESSO.Value);
                        item.NR_CSI = SqlHelpers.ObterCSIPorProcesso(db, item.CD_PROCESSORESERVA);
                    }
                }

                return lstDUE;
            }
        }


        public void AlimentarRetornoDespacho(int idDUE, RestResponse<PortalUnicoSiscomex.RetornoConsulta> consultaPortal)
        {

            int idSituacao = (int)consultaPortal.Data.situacaoDUE;
            DateTime dtSituacao = Convert.ToDateTime(consultaPortal.Data.dataSituacaoDUE);
            string dsSituacao = "";
            int idAdm = (int)consultaPortal.Data.controleAdministrativo;
            int idBloqueio = (int)consultaPortal.Data.indicadorBloqueio;
            DateTime dtConsulta = DateTime.Now;
            string nrDeclarante = consultaPortal.Data.exportadores[0].numero;

            DUE_SITUACAO due_sit = db.DUE_SITUACAO.FirstOrDefault(p => p.CD_SITUACAO == idSituacao);
            if (due_sit != null)
            {
                dsSituacao = due_sit.DS_SITUACAO;
            }
            DUE_SITUACAO_HISTORICO due_hist = db.DUE_SITUACAO_HISTORICO.FirstOrDefault(x => x.CD_DUE == idDUE && x.CD_SITUACAO == consultaPortal.Data.situacaoDUE);
            if (due_hist != null)
            {
                due_hist.CD_CONTROLE_ADMINISTRATIVO = idAdm;
                due_hist.CD_INDICARDOR_BLOQUEIO = idBloqueio;
                due_hist.DT_SITUACAO = dtSituacao;
                due_hist.DT_CONSULTA = DateTime.Now;
                db.SaveChanges();
            }
            else
            {
                DUE_SITUACAO_HISTORICO due_insert = new DUE_SITUACAO_HISTORICO();
                due_insert.CD_DUE = idDUE;
                due_insert.CD_CONTROLE_ADMINISTRATIVO = idAdm;
                due_insert.CD_INDICARDOR_BLOQUEIO = idBloqueio;
                due_insert.CD_SITUACAO = idSituacao;
                due_insert.DS_SITUACAO = dsSituacao;
                due_insert.DT_SITUACAO = dtSituacao;
                due_insert.DT_CONSULTA = dtConsulta;
                due_insert.NR_DECLARANTE = nrDeclarante;
                db.DUE_SITUACAO_HISTORICO.Add(due_insert);
                db.SaveChanges();
            }
        }

        public void BaixaHistorico(int idHistorico)
        {
            //Baixa o Histórico como lido pelo sistema
            DUE_SITUACAO_HISTORICO hist = db.DUE_SITUACAO_HISTORICO.FirstOrDefault(x => x.CD_SITUACAO_HISTORICO == idHistorico);
            if (hist != null)
            {
                hist.DT_ATUALIZADO = DateTime.Now;
                db.SaveChanges();
            }
        }
        public bool AlimentarRetornoAcompanhamentoDUE(int idLog, RetornoSituacao conteudo, string dsRecebido)
        {
            #region Coleta os dados de retorno
            try
            {
                int idSituacao = 0;
                string dsSituacao = "";

                bool dueporRUC = false;
                //SELECTIONAR A DUE
                int idDUE = 0;
                int icContigente = 0;
                DataBase.DUE due = db.DUE.FirstOrDefault(x => x.CD_NUMERO_DUE == conteudo.due.numero);

                if (due == null)
                {
                    DataBase.DUE duex = db.DUE.FirstOrDefault(x => x.CD_NUMERO_RUC == conteudo.due.ruc);
                    if (duex != null)
                    {
                        due = duex;
                        idDUE = due.CD_DUE;
                        dueporRUC = true;

                    }
                    else
                    {
                        PROCESSOS processo = db.PROCESSOS.FirstOrDefault(x => x.NR_DUE == conteudo.due.numero || x.CD_RUC == conteudo.due.ruc);
                        if (processo != null)
                        {
                            idDUE = processo.CD_PROCESSO;
                            icContigente = 1;
                        }
                    }
                }
                else
                    idDUE = due.CD_DUE;

            #endregion
                //Recupera dados da DUE
                if (idDUE != 0)
                {
                    string dia, mes, ano, hora, min, sec, mil;
                    string dataFormatada = "";
                    dia = conteudo.data.Substring(0, 2);
                    mes = conteudo.data.Substring(3, 2);
                    ano = conteudo.data.Substring(6, 4);
                    hora = conteudo.data.Substring(11, 2);
                    min = conteudo.data.Substring(14, 2);
                    sec = conteudo.data.Substring(17, 2);
                    try
                    {
                        mil = conteudo.data.Substring(20, 3);
                    }
                    catch
                    {
                        mil = "000";
                    }

                    //dataFormatada = ano + "/" + mes + "/" + dia + " " + hora + ":" + min + ":" + sec;
                    dataFormatada = ano + "/" + mes + "/" + dia + " " + hora + ":" + min + ":" + sec + "." + mil;

                    DateTime dtSituacao = Convert.ToDateTime(dataFormatada);

                    DateTime dtConsulta = DateTime.Now;

                    Email email = new Email();
                    List<string> anexo = new List<string>();

                    DUE_SITUACAO due_sitiacao = db.DUE_SITUACAO.FirstOrDefault(p => p.ID_SITUACAO == conteudo.tipo);
                    if (due_sitiacao != null)
                    {
                        dsSituacao = due_sitiacao.DS_SITUACAO;
                        idSituacao = due_sitiacao.CD_SITUACAO;
                    }

                    if (icContigente == 0)
                    {
                        //DataBase.DUE due = db.DUE.FirstOrDefault(x => x.CD_DUE == idDUE);


                        //Força atualizar status dos processos
                        if (due != null)
                        {
                            var due_historico = (from h in db.DUE_SITUACAO_HISTORICO
                                                 where h.CD_DUE == idDUE
                                                 orderby h.DT_SITUACAO2
                                                 select h
                                                     ).OrderByDescending(x => x.DT_SITUACAO2).FirstOrDefault();

                            if (due_historico != null)
                            {
                                if ((due_historico.DT_SITUACAO2 > dtSituacao) && (idSituacao != 40) && (idSituacao != 21) && (idSituacao != 70))
                                {
                                    LOG_NOTICACAO_DUE log1 = db.LOG_NOTICACAO_DUE.FirstOrDefault(x => x.ID_LOG == idLog);
                                    if (log1 != null)
                                    {
                                        //Grava todo histórico que receber
                                        DUE_SITUACAO_HISTORICO due_insert = new DUE_SITUACAO_HISTORICO();
                                        due_insert.CD_DUE = idDUE;
                                        due_insert.SG_MODO = "D";
                                        due_insert.CD_SITUACAO = idSituacao;
                                        due_insert.DS_SITUACAO = dsSituacao;
                                        due_insert.NR_DUE = conteudo.due.numero;
                                        due_insert.NR_RUC = conteudo.due.ruc;
                                        due_insert.DT_SITUACAO = dtSituacao;
                                        due_insert.DT_SITUACAO2 = dtSituacao;
                                        due_insert.DT_CONSULTA = log1.DT_LOG;
                                        due_insert.DS_RECEBIDO = dsRecebido;
                                        db.DUE_SITUACAO_HISTORICO.Add(due_insert);

                                        log1.DT_ATUALIZADO = DateTime.Now;
                                        db.SaveChanges();
                                    }

                                    return true;

                                }

                            }
                            bool bAtualizou = false;
                            due.CD_STATUS_HISTORICO = idSituacao;
                            //Se DUE registrada e a mesma não foi 
                            //DateTime dtTransmissao = (DateTime)due.DT_TRANSMISSAO;
                            //dtTransmissao = dtTransmissao.AddMinutes(20);
                            if (due.CD_NUMERO_DUE == null)
                                due.CD_NUMERO_DUE = conteudo.due.numero;

                            if (idSituacao == 10 && due.DT_TRANSMISSAO == null)
                            {
                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = 10;
                                due.DS_SITUACAO = dsSituacao;
                                due.DT_TRANSMISSAO = dtSituacao;
                                db.SaveChanges();
                                bAtualizou = true;
                            }

                            if (idSituacao == 11 && due.DT_TRANSMISSAO != null)
                            {
                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = 11;
                                due.DS_SITUACAO = dsSituacao;

                                db.SaveChanges();
                                bAtualizou = true;
                            }

                            //Desembaraçado pronto para embarque
                            if ((idSituacao == 40) && due.DT_DESEMBARACO == null)
                            {

                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = 40;
                                due.DS_SITUACAO = dsSituacao;
                                due.DT_DESEMBARACO = dtSituacao;

                                db.SaveChanges();
                                bAtualizou = true;
                                //Retornar dados completo da DUE/PROCESSO
                                List<camposDUE> dadosDUE = retornaDUE(idDUE, icContigente);
                                if (due.CD_PROCESSO != null)
                                {
                                    int cd_processo = (int)due.CD_PROCESSO;

                                    if (strEmailDesembaraco != "")
                                    {
                                        //if (dadosDUE.FirstOrDefault().CD_ORIGEM == 128)
                                        email.EnviaEmailDUE(strEmailDesembaraco, conteudo.tipo, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE.FirstOrDefault());
                                    }
                                    // Caso o desembaraço seja no redex SATEL de SANTOS envia e-mail para o terminal avisando do desembaraço
                                    //if (dadosDUE.FirstOrDefault().CD_RECINTO_DESPACHO == "8932762")
                                    //email.EnviaEmailDUETerminalDespacho(dadosDUE.FirstOrDefault().DS_EMAIL_RECINTO_DESPACHO, conteudo.tipo, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE.FirstOrDefault());


                                    //Se não existir outra DUE no processo pendente então gera o follow-up
                                    DataBase.DUE dueAux = db.DUE.FirstOrDefault(x => x.CD_PROCESSO == cd_processo && x.CD_DUE != idDUE && x.DT_CANCELADO == null && ((x.IC_STATUS_PARA_ENVIO_TRANSMISSAO != 40)));
                                    if (dueAux == null)
                                    {
                                        //Atualiza o status dos containers do processo 
                                        atualizaStatusProcesso(due.CD_DUE, 1);
                                        insereFollowUpDUE(due.CD_DUE, 1, DateTime.Now, "D");
                                        atualizaAtividadesdoSistema(due.CD_DUE, 1, "PEXDES");

                                    }
                                    if (dadosDUE.FirstOrDefault().CD_RECINTO_EMBARQUE_ENTIDADE != null)
                                    {
                                        if (dadosDUE.FirstOrDefault().CD_RECINTO_EMBARQUE_ENTIDADE != dadosDUE.FirstOrDefault().CD_RECINTO_EMBARQUE_PROCESSO)
                                        {
                                            email.EnviaEmailDUETerminalDespacho(strEmailDUE, conteudo.tipo, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE.FirstOrDefault());
                                            //retornaAnalistaProcesso(idDUE, "D", conteudo.tipo, dtSituacao, dadosDUE.FirstOrDefault()); COMENTADO, EMAIL PARA NOTIFICAR RECINTO DIVERGENTE, MAS ALERTANDO SOBRE DESEMBARAÇO

                                        }
                                    }
                                }

                            }
                            //Embarque Antecipado
                            if ((idSituacao == 24 || idSituacao == 25 || idSituacao == 26))
                            {
                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = idSituacao;
                                due.DS_SITUACAO = dsSituacao;
                                db.SaveChanges();
                                bAtualizou = true;
                                atualizaAtividadesdoSistema(due.CD_DUE, 1, "PEXEAA");

                            }


                            //Desembaraçada com Bloqueio, enviar email avisando dessa DUE
                            if (idSituacao == 35 && due.DT_BLOQUEIO_ADM == null)
                            {
                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = idSituacao;
                                due.DS_SITUACAO = dsSituacao;

                                due.DT_BLOQUEIO_ADM = dtSituacao;
                                db.SaveChanges();
                                bAtualizou = true;

                                camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();
                                email.EnviaEmailDUE(strEmailDesembaraco, conteudo.tipo, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                                //camposDUE dadosDUE = duex.retornaDUE(idDUE, icContigente).FirstOrDefault();
                                atualizaAtividadesdoSistema(due.CD_DUE, 1, "PEXCAF");

                            }
                            if (idSituacao == 36 && due.DT_BLOQUEIO_ADM == null)
                            {
                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = idSituacao;
                                due.DS_SITUACAO = dsSituacao;

                                due.DT_BLOQUEIO_ADM = dtSituacao;
                                db.SaveChanges();
                                bAtualizou = true;
                                atualizaAtividadesdoSistema(due.CD_DUE, 1, "PEXDPL");
                                //camposDUE dadosDUE = duex.retornaDUE(idDUE, icContigente).FirstOrDefault();

                            }
                            //Caiu em canal laranja ou vermelho, enviar email avisando.
                            if (idSituacao == 21 && due.DT_CANAL_VERMELHO == null)
                            {
                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = idSituacao;
                                due.DS_SITUACAO = dsSituacao;

                                due.DT_CANAL_VERMELHO = dtSituacao;

                                db.SaveChanges();
                                bAtualizou = true;

                                camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();

                                int cd_processo = (int)due.CD_PROCESSO;
                                insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "V");
                                atualizaAtividadesdoSistema(due.CD_DUE, 1, "PEXCVE");

                                email.EnviaEmailDUE(emailDiretoria, conteudo.tipo, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);

                            }
                            if (idSituacao == 30 && due.DT_ANALISE_FISCAL == null)
                            {
                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = idSituacao;
                                due.DS_SITUACAO = dsSituacao;

                                due.DT_ANALISE_FISCAL = dtSituacao;
                                /*
                                bool bCanalVermelho = false;
                                if (due.DT_CANAL_VERMELHO == null)
                                {
                                    due.DT_CANAL_VERMELHO = dtSituacao;
                                    bCanalVermelho = true;

                                }
                                bAtualizou = true;
                                db.SaveChanges();

                                camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();


                                if (bCanalVermelho)
                                {
                                    insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "V");

                                    email.EnviaEmailDUE(emailDiretoria, "CANAL VERMELHO", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);

                                }
                                */

                                insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "F");
                                atualizaAtividadesdoSistema(due.CD_DUE, 1, "PEXANF");
                                int cd_processo = (int)due.CD_PROCESSO;
                                //insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "V");


                                if (strEmailDesembaraco != "")
                                {
                                    //if (dadosDUE.CD_ORIGEM == 128)
                                    camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();
                                    email.EnviaEmailDUE(strEmailDesembaraco, conteudo.tipo, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);

                                }

                            }
                            if (idSituacao == 81 && due.DT_EXPIRACAO_PRAZO == null)
                            {

                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = idSituacao;
                                due.DS_SITUACAO = dsSituacao;

                                due.DT_EXPIRACAO_PRAZO = dtSituacao;
                                due.DT_CANCELADO = dtSituacao;
                                due.CD_USUARIO_CANCELOU = 1;
                                bAtualizou = true;
                                db.SaveChanges();

                                //CANCELAR AS NOTAS DA DUE
                                var duenf = (from nf in db.DUE_NF
                                             where nf.CD_DUE == due.CD_DUE
                                             select new { nf.CD_NF }
                                             ).ToList();
                                foreach (var conteudo_nf in duenf)
                                {

                                    DataBase.DUE_NF due_nf = db.DUE_NF.FirstOrDefault(x => x.CD_NF == conteudo_nf.CD_NF);
                                    if (due_nf != null)
                                    {
                                        due_nf.DT_CANCELADA = DateTime.Now;
                                        db.SaveChanges();
                                    }
                                }

                                /*********************** EXCLUIR EXTRATO REGISTRADO E AVERBADO ********************************************/

                                var lstDocumento = (from doc in db.TBL_DOCUMENTO
                                                    where doc.CD_DUE == idDUE && (doc.CD_TIPO_DOCUMENTO == 18 || doc.CD_TIPO_DOCUMENTO == 20)
                                                    select new listaDocumentos
                                                    {
                                                        CD_DOCUMENTO = doc.CD_DOCUMENTO,
                                                        DS_URL_DOCUMENTO = doc.DS_URL_DOCUMENTO
                                                    }).ToList();

                                foreach (var itemDoc in lstDocumento)
                                {
                                    string dsURLDocumento = itemDoc.DS_URL_DOCUMENTO;

                                    try
                                    {


                                        string nmCaminhoDocumento = ConfigurationSettings.AppSettings["nmCaminhoDocumento"].ToString();
                                        string nmCaminhoCompartilhado = ConfigurationSettings.AppSettings["nmCaminhoCompartilhado"].ToString();

                                        string dsURLDocumentoCompartilhadoDUE = dsURLDocumento.Replace(nmCaminhoDocumento, nmCaminhoCompartilhado);
                                        if (System.IO.File.Exists(dsURLDocumentoCompartilhadoDUE))
                                        {
                                            System.IO.File.Delete(dsURLDocumentoCompartilhadoDUE);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        //email.EnviaEmailErro("fabricioisidro@mdlcomex.com.br", "Erro ao remover o extrato - Robo DUE", "Erro ao remover o extrato da DUE: " + idDUE.ToString());
                                    }

                                    TBL_DOCUMENTO removerDoc = db.TBL_DOCUMENTO.SingleOrDefault(x => x.CD_DOCUMENTO == itemDoc.CD_DOCUMENTO);
                                    db.TBL_DOCUMENTO.Remove(removerDoc);
                                    db.SaveChanges();
                                }
                                /*********************** EXCLUIR EXTRATO REGISTRADO ********************************************/


                                /*
                                //Quando Cancelar a DUE também cancela a LPCO dessa DUE no sistema
                                var lpcos = (from lpco in db.DUE_NF_LPCO
                                             join nf in db.DUE_NF on lpco.CD_DUE_NF_LPCO equals nf.CD_DUE_NF_LPCO
                                             where nf.CD_DUE == idDUE
                                             select lpco).ToList();
                                foreach (var item in lpcos) {
                                    
                                    DUE_NF_LPCO dlpco = db.DUE_NF_LPCO.FirstOrDefault(x => x.CD_DUE_NF_LPCO == item.CD_DUE_NF_LPCO);
                                    if (dlpco != null) {
                                        dlpco.IC_SITUACAO = "CANCELADO";
                                        dlpco.DT_CANCELADO = dtSituacao;
                                        db.SaveChanges();
                                    }
                                }
                                */

                                insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "P");
                                atualizaAtividadesdoSistema(due.CD_DUE, 1, "PEXCEP");
                                camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();

                                int cd_processo = (int)due.CD_PROCESSO;
                                email.EnviaEmailDUE(strEmailDUE, conteudo.tipo, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                                //Avisar analista que abriu o processo
                                retornaAnalistaProcesso(idDUE, "P", conteudo.tipo, dtSituacao, dadosDUE);
                                //Marca o status 2 para DUE EXPIRADA
                                //SelecionaProcessoStatus(idDUE);
                            }

                            if ((idSituacao == 80 || idSituacao == 82 || idSituacao == 83 || idSituacao == 86) && due.DT_CANCELADO == null)
                            {
                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = idSituacao;
                                due.DS_SITUACAO = dsSituacao;

                                due.DT_CANCELADO = dtSituacao;
                                due.CD_USUARIO_CANCELOU = 1;
                                bAtualizou = true;
                                db.SaveChanges();

                                //CANCELAR AS NOTAS DA DUE
                                var duenf = (from nf in db.DUE_NF
                                             where nf.CD_DUE == due.CD_DUE
                                             select new { nf.CD_NF }
                                             ).ToList();
                                foreach (var conteudo_nf in duenf)
                                {

                                    DataBase.DUE_NF due_nf = db.DUE_NF.FirstOrDefault(x => x.CD_NF == conteudo_nf.CD_NF);
                                    if (due_nf != null)
                                    {
                                        due_nf.DT_CANCELADA = DateTime.Now;
                                        db.SaveChanges();
                                    }
                                }

                                /*********************** EXCLUIR EXTRATO REGISTRADO E AVERBADO ********************************************/

                                var lstDocumento = (from doc in db.TBL_DOCUMENTO
                                                    where doc.CD_DUE == idDUE && (doc.CD_TIPO_DOCUMENTO == 18 || doc.CD_TIPO_DOCUMENTO == 20)
                                                    select new listaDocumentos
                                                    {
                                                        CD_DOCUMENTO = doc.CD_DOCUMENTO,
                                                        DS_URL_DOCUMENTO = doc.DS_URL_DOCUMENTO
                                                    }).ToList();

                                foreach (var itemDoc in lstDocumento)
                                {
                                    string dsURLDocumento = itemDoc.DS_URL_DOCUMENTO;

                                    try
                                    {


                                        string nmCaminhoDocumento = ConfigurationSettings.AppSettings["nmCaminhoDocumento"].ToString();
                                        string nmCaminhoCompartilhado = ConfigurationSettings.AppSettings["nmCaminhoCompartilhado"].ToString();

                                        string dsURLDocumentoCompartilhadoDUE = dsURLDocumento.Replace(nmCaminhoDocumento, nmCaminhoCompartilhado);
                                        if (System.IO.File.Exists(dsURLDocumentoCompartilhadoDUE))
                                        {
                                            System.IO.File.Delete(dsURLDocumentoCompartilhadoDUE);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        //email.EnviaEmailErro("fabricioisidro@mdlcomex.com.br", "Erro ao remover o extrato - Robo DUE", "Erro ao remover o extrato da DUE: " + idDUE.ToString());
                                    }

                                    TBL_DOCUMENTO removerDoc = db.TBL_DOCUMENTO.SingleOrDefault(x => x.CD_DOCUMENTO == itemDoc.CD_DOCUMENTO);
                                    db.TBL_DOCUMENTO.Remove(removerDoc);
                                    db.SaveChanges();
                                }
                                /*********************** EXCLUIR EXTRATO REGISTRADO ********************************************/



                                /*
                                //Quando Cancelar a DUE também cancela a LPCO dessa DUE no sistema
                                var lpcos = (from lpco in db.DUE_NF_LPCO
                                             join nf in db.DUE_NF on lpco.CD_DUE_NF_LPCO equals nf.CD_DUE_NF_LPCO
                                             where nf.CD_DUE == idDUE
                                             select lpco).ToList();
                                foreach (var item in lpcos)
                                {

                                    DUE_NF_LPCO dlpco = db.DUE_NF_LPCO.FirstOrDefault(x => x.CD_DUE_NF_LPCO == item.CD_DUE_NF_LPCO);
                                    if (dlpco != null)
                                    {
                                        dlpco.IC_SITUACAO = "CANCELADO";
                                        dlpco.DT_CANCELADO = dtSituacao;
                                        db.SaveChanges();
                                    }
                                }
                                */
                                insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "C");
                                atualizaAtividadesdoSistema(due.CD_DUE, 1, "PEXCPA");
                                camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();

                                int cd_processo = (int)due.CD_PROCESSO;
                                //insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "V");
                                email.EnviaEmailDUE(strEmailSuporte, conteudo.tipo + idSituacao.ToString(), dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                                email.EnviaEmailDUE(strEmailDUE, conteudo.tipo + idSituacao.ToString(), dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                                //Avisar analista que abriu o processo
                                retornaAnalistaProcesso(idDUE, "C", conteudo.tipo, dtSituacao, dadosDUE);

                            }//Grava a data de quando a DUE foi Averbada.
                            if (idSituacao == 70 || idSituacao == 97)
                            {
                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = idSituacao;
                                due.DS_SITUACAO = dsSituacao;

                                due.DT_ABERBADO = dtSituacao;
                                bAtualizou = true;
                                db.SaveChanges();



                            }
                            if (idSituacao == 106 || idSituacao == 107 || idSituacao == 102 || idSituacao == 194 || idSituacao == 117 || idSituacao == 116 ||
                                idSituacao == 114 || idSituacao == 115 || idSituacao == 108 || idSituacao == 111 ||
                                idSituacao == 92 || idSituacao == 98 || idSituacao == 96 || idSituacao == 95 || idSituacao == 94)
                            {
                                camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();
                                email.EnviaEmailDUE(strEmailDesembaraco, conteudo.tipo, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                                atualizaAtividadesdoSistema(due.CD_DUE, 1, "PEXEFL");
                            }
                            if (dueporRUC)
                            {
                                due.CD_NUMERO_DUE = conteudo.due.numero;
                                due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = idSituacao;
                                due.DS_SITUACAO = dsSituacao;
                                db.SaveChanges();
                                bAtualizou = true;
                            }
                            //Só grava se não entrou em nenhum if
                            if (!bAtualizou)
                                db.SaveChanges();

                            //Atualiza a data do log para não puxar novamente
                            LOG_NOTICACAO_DUE log = db.LOG_NOTICACAO_DUE.FirstOrDefault(x => x.ID_LOG == idLog);
                            if (log != null)
                            {
                                //Grava todo histórico que receber
                                DUE_SITUACAO_HISTORICO due_insert = new DUE_SITUACAO_HISTORICO();
                                due_insert.CD_DUE = idDUE;
                                due_insert.SG_MODO = "D";
                                due_insert.CD_SITUACAO = idSituacao;
                                due_insert.DS_SITUACAO = dsSituacao;
                                due_insert.NR_DUE = conteudo.due.numero;
                                due_insert.NR_RUC = conteudo.due.ruc;
                                due_insert.DT_SITUACAO = dtSituacao;
                                due_insert.DT_SITUACAO2 = dtSituacao;
                                due_insert.DT_CONSULTA = log.DT_LOG;
                                due_insert.DS_RECEBIDO = dsRecebido;
                                db.DUE_SITUACAO_HISTORICO.Add(due_insert);

                                log.DT_ATUALIZADO = DateTime.Now;
                                db.SaveChanges();
                            }
                            /*Baixa o Histórico como lido pelo sistema
                            DUE_SITUACAO_HISTORICO hist = db.DUE_SITUACAO_HISTORICO.FirstOrDefault(x => x.CD_SITUACAO_HISTORICO == idHistorico);
                            if (hist != null)
                            {
                                hist.DT_ATUALIZADO = DateTime.Now;
                                hist.CD_SITUACAO = idSituacao;
                                hist.DS_SITUACAO = dsSituacao;
                                db.SaveChanges();
                            }
                            */
                        }
                    }
                    else
                    {
                        PROCESSOS processo = db.PROCESSOS.FirstOrDefault(x => x.CD_PROCESSO == idDUE);

                        if (processo != null)
                        {
                            //Força atualizar status dos processos
                            //atualizaStatusProcesso2(processo.CD_PROCESSO, 1);
                            var due_historico = (from h in db.DUE_SITUACAO_HISTORICO
                                                 where h.CD_PROCESSO == idDUE
                                                 orderby h.DT_SITUACAO2 descending
                                                 select h
                                                     ).FirstOrDefault();

                            if (due_historico != null)
                            {
                                if (due_historico.DT_SITUACAO2 >= dtSituacao)
                                {
                                    LOG_NOTICACAO_DUE log1 = db.LOG_NOTICACAO_DUE.FirstOrDefault(x => x.ID_LOG == idLog);
                                    if (log1 != null)
                                    {
                                        //Grava todo histórico que receber
                                        log1.DT_ATUALIZADO = DateTime.Now;
                                        db.SaveChanges();
                                    }
                                    return false;
                                }

                            }

                            processo.CD_STATUS_HISTORICO_DUE = idSituacao;
                            //Grava o número
                            processo.NR_DUE = conteudo.due.numero;
                            //Se DUE registrada e a mesma não foi 
                            //DateTime dtTransmissao = (DateTime)processo.DT_REGISTRO_DUE;
                            //dtTransmissao = dtTransmissao.AddMinutes(20);
                            //Desembaraçado pronto para embarque
                            if (idSituacao == 10 && processo.DT_REGISTRO_DUE == null)
                            {
                                processo.IC_STATUS_DUE = 10;

                                processo.DT_REGISTRO_DUE = dtSituacao;
                                db.SaveChanges();

                            }

                            if (idSituacao == 11)
                            {
                                processo.IC_STATUS_DUE = 11;
                                //due.DS_SITUACAO = dsSituacao;

                                db.SaveChanges();

                            }
                            if (idSituacao == 40 && processo.DT_DESEMBARACO_DUE == null)
                            {
                                processo.IC_STATUS_DUE = idSituacao;
                                processo.DT_DESEMBARACO_DUE = dtSituacao;

                                db.SaveChanges();
                                //Retornar dados completo da DUE/PROCESSO
                                camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();

                                if (strEmailDesembaraco != "")
                                {
                                    //if (dadosDUE.CD_ORIGEM == 128)
                                    email.EnviaEmailDUE(strEmailDesembaraco, conteudo.tipo, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                                }


                                //Atualiza o status dos containers do processo 
                                atualizaStatusProcesso2(processo.CD_PROCESSO, 1);
                                InsereFollowUpProcesso(processo.CD_PROCESSO, 5, 1, DateTime.Now);
                                atualizaAtividadesdoSistema(processo.CD_PROCESSO, 1, "PEXDES", icContigente);

                            }
                            
                            //Embarque Antecipado
                            if ((idSituacao == 24 || idSituacao == 25 || idSituacao == 26))
                            {
                                processo.IC_STATUS_DUE = idSituacao;
                                //processo.DS_SITUACAO = dsSituacao;
                                db.SaveChanges();
                                //bAtualizou = true;
                                atualizaAtividadesdoSistema(processo.CD_PROCESSO, 1, "PEXEAA", 1);
                            }
                            //Caiu em canal laranja ou vermelho, enviar email avisando.
                            if (idSituacao == 21 && processo.DT_CANAL_VERMELHO == null)
                            {
                                processo.IC_STATUS_DUE = idSituacao;
                                processo.DT_CANAL_VERMELHO = dtSituacao;

                                db.SaveChanges();

                                camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();


                                InsereFollowUpProcesso(processo.CD_PROCESSO, 38, 1, dtSituacao);


                                //email.EnviaEmailDUE(emailDiretoria, conteudo.tipo, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                                //Envia para suporte também
                                email.EnviaEmailDUE(strEmailSuporte, conteudo.tipo, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                                if (strEmailDesembaraco != "")
                                {
                                    email.EnviaEmailDUE(strEmailDesembaraco, conteudo.tipo, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                                }

                                //Avisar analista que abriu o processo
                                retornaAnalistaProcesso(idDUE, "V", conteudo.tipo, dtSituacao, dadosDUE);
                                atualizaAtividadesdoSistema(processo.CD_PROCESSO, 1, "PEXCVE", 1);

                            }
                            if (idSituacao == 30 && processo.DT_ANALISE_FISCAL == null)
                            {
                                processo.IC_STATUS_DUE = idSituacao;
                                processo.DT_ANALISE_FISCAL = dtSituacao;

                                db.SaveChanges();
                                InsereFollowUpProcesso(processo.CD_PROCESSO, 77, 1, dtSituacao);
                                atualizaAtividadesdoSistema(processo.CD_PROCESSO, 1, "PEXANF", 1);

                            }
                            if (idSituacao == 81 && processo.DT_EXPIRACAO_PRAZO == null)
                            {
                                processo.IC_STATUS_DUE = idSituacao;
                                processo.DT_EXPIRACAO_PRAZO = dtSituacao;

                                db.SaveChanges();

                                InsereFollowUpProcesso(processo.CD_PROCESSO, 79, 1, dtSituacao);
                                camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();



                                //email.EnviaEmailDUE(strEmailSuporte, conteudo.tipo, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                                email.EnviaEmailDUE(strEmailDUE, conteudo.tipo, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                                //Avisar analista que abriu o processo
                                retornaAnalistaProcesso(idDUE, "P", conteudo.tipo, dtSituacao, dadosDUE);
                                atualizaAtividadesdoSistema(processo.CD_PROCESSO, 1, "PEXCEP", 1);
                            }


                            if ((idSituacao == 80 || idSituacao == 82 || idSituacao == 83 || idSituacao == 86))
                            {
                                processo.IC_STATUS_DUE = idSituacao;


                                db.SaveChanges();

                                //insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "C");
                                atualizaAtividadesdoSistema(processo.CD_PROCESSO, 1, "PEXCPA", 1);
                            }

                            if (idSituacao == 106 || idSituacao == 107 || idSituacao == 102 || idSituacao == 194 || idSituacao == 117 || idSituacao == 116 ||
                                idSituacao == 114 || idSituacao == 115 || idSituacao == 108 || idSituacao == 111 ||
                                idSituacao == 92 || idSituacao == 98 || idSituacao == 96 || idSituacao == 95 || idSituacao == 94)
                            {
                                camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();
                                email.EnviaEmailDUE(strEmailDesembaraco, conteudo.tipo, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                                atualizaAtividadesdoSistema(processo.CD_PROCESSO, 1, "PEXEFL", 1);
                            }

                            if (idSituacao == 70)
                            {
                                processo.IC_STATUS_DUE = idSituacao;
                                processo.DT_AVERBADO = dtSituacao;

                            }
                            LOG_NOTICACAO_DUE log = db.LOG_NOTICACAO_DUE.FirstOrDefault(x => x.ID_LOG == idLog);
                            if (log != null)
                            {
                                //Grava todo histórico que receber

                                DUE_SITUACAO_HISTORICO due_insert = new DUE_SITUACAO_HISTORICO();
                                due_insert.CD_DUE = null;
                                due_insert.SG_MODO = "P";
                                due_insert.CD_PROCESSO = idDUE;
                                due_insert.CD_SITUACAO = idSituacao;
                                due_insert.DS_SITUACAO = dsSituacao;
                                due_insert.NR_DUE = conteudo.due.numero;
                                due_insert.NR_RUC = conteudo.due.ruc;
                                due_insert.DT_SITUACAO = dtSituacao;
                                due_insert.DT_SITUACAO2 = dtSituacao;
                                due_insert.DT_CONSULTA = DateTime.Now;
                                due_insert.DS_RECEBIDO = dsRecebido;
                                db.DUE_SITUACAO_HISTORICO.Add(due_insert);

                                log.DT_ATUALIZADO = DateTime.Now;

                                db.SaveChanges();
                            }
                        }
                    }
                    //return true;
                }
                else
                {
                    LOG_NOTICACAO_DUE log = db.LOG_NOTICACAO_DUE.FirstOrDefault(x => x.ID_LOG == idLog);
                    if (log != null)
                    {
                        db.LOG_NOTICACAO_DUE.Remove(log);
                        //log.DT_ATUALIZADO = DateTime.Now;

                        db.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                return false;
            }


        }
        public void BaixaDUEProcessoNaoExiste(int idDUE)
        {
            PROCESSOS processo = db.PROCESSOS.FirstOrDefault(x => x.CD_PROCESSO == idDUE);

            if (processo != null)
            {
                //Força atualizar status dos processos
                //Colocar como expiração de prazo
                processo.IC_STATUS_DUE = 81;
                processo.DT_EXPIRACAO_PRAZO = DateTime.Now;
                db.SaveChanges();

            }
        }
        public bool webHooksContigencia(IRestResponse<PortalUnicoSiscomex.RetornoConsulta> consultaPortal)
        {

            #region Coleta os dados de retorno
            int idSituacao = (int)consultaPortal.Data.situacaoDUE;
            DateTime dtSituacao = Convert.ToDateTime(consultaPortal.Data.dataSituacaoDUE);
            string dsSituacao = "";
            string dsIDSituacao = "";
            int idAdm = (int)consultaPortal.Data.controleAdministrativo;
            int idBloqueio = (int)consultaPortal.Data.indicadorBloqueio;
            int icSituacaoCarga = (int)consultaPortal.Data.situacaoCarga[0];
            string cdRecintoDespacho = consultaPortal.Data.codigoRecintoAduaneiroDespacho;
            string cdRecintoEmbarque = consultaPortal.Data.codigoRecintoAduaneiroEmbarque;
            DateTime dtConsulta = DateTime.Now;
            string nrDeclarante = consultaPortal.Data.exportadores[0].numero;
            string nrDUE = consultaPortal.Data.numeroDUE;
            string nrRUC = consultaPortal.Data.numeroRUC;


            DUE_SITUACAO due_sit = db.DUE_SITUACAO.FirstOrDefault(p => p.CD_SITUACAO == idSituacao);
            if (due_sit != null)
            {
                dsSituacao = due_sit.DS_SITUACAO;
                dsIDSituacao = due_sit.ID_SITUACAO;
            }
            //Só envia se a DUE estiver na situação de Averbada.
            if (idSituacao != 70)
                return true;

            string sMotawebHooks = "";

            sMotawebHooks = " { \"tipo\": \"" + dsIDSituacao + "\"," +
                            "\"descricao\": \"" + dsSituacao + "\"," +
                            "\"data\": \"" + dtSituacao + ".001\"," +
                            "\"due\": {\"numero\": \"" + nrDUE + "\"," +
                            "\"ruc\": \"" + nrRUC + "\"    }  }";

            //Gera registro para ser lido pelo WebHooks
            LOG_NOTICACAO_DUE verifica = db.LOG_NOTICACAO_DUE.FirstOrDefault(x => x.DS_MENSAGEM == sMotawebHooks);
            if (verifica == null)
            {
                LOG_NOTICACAO_DUE log_due = new LOG_NOTICACAO_DUE();
                log_due.DT_LOG = DateTime.Now;
                log_due.DS_MENSAGEM = sMotawebHooks;
                db.LOG_NOTICACAO_DUE.Add(log_due);
                db.SaveChanges();
            }
            return true;

            #endregion
        }
        public int AlimentarRetornoAcompanhamentoDUE(int idDUE, int icContigente, IRestResponse<PortalUnicoSiscomex.RetornoConsulta> consultaPortal)
        {
            #region Coleta os dados de retorno
            int idSituacao = (int)consultaPortal.Data.situacaoDUE;
            DateTime dtSituacao = Convert.ToDateTime(consultaPortal.Data.dataSituacaoDUE);
            string dsSituacao = "";
            int idAdm = (int)consultaPortal.Data.controleAdministrativo;
            int idBloqueio = (int)consultaPortal.Data.indicadorBloqueio;
            int icSituacaoCarga = (int)consultaPortal.Data.situacaoCarga[0];
            string cdRecintoDespacho = consultaPortal.Data.codigoRecintoAduaneiroDespacho;
            string cdRecintoEmbarque = consultaPortal.Data.codigoRecintoAduaneiroEmbarque;
            DateTime dtConsulta = DateTime.Now;
            string nrDeclarante = consultaPortal.Data.exportadores[0].numero;

            Email email = new Email();
            List<string> anexo = new List<string>();
            DUE_SITUACAO due_sit = db.DUE_SITUACAO.FirstOrDefault(p => p.CD_SITUACAO == idSituacao);
            if (due_sit != null)
            {
                dsSituacao = due_sit.DS_SITUACAO;
            }
            #endregion
            //Recupera dados da DUE
            if (icContigente == 0)
            {
                DataBase.DUE due = db.DUE.FirstOrDefault(x => x.CD_DUE == idDUE);
                //Força atualizar status dos processos
                //atualizaStatusProcesso(due.CD_DUE, 1);
                if (due != null)
                {

                    due.IC_STATUS_PARA_ENVIO_TRANSMISSAO = idSituacao;
                    due.DS_SITUACAO = dsSituacao;
                    due.IC_BLOQUEIO = idBloqueio;
                    due.IC_CONTROLE_ADM = idAdm;
                    due.IC_SITUACAO_CARGA = icSituacaoCarga;
                    //Se DUE registrada e a mesma não foi 
                    DateTime dtTransmissao = (DateTime)due.DT_TRANSMISSAO;
                    dtTransmissao = dtTransmissao.AddMinutes(20);
                    if (idSituacao == 10 && icSituacaoCarga == 0 && dtTransmissao < DateTime.Now)
                    {
                        //Retornar dados completo da DUE/PROCESSO
                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();

                        //Verificar se o recinto de despacho bate o recinto do processo
                        //Verifica se na DUE o recinto de despacho é o de embarque
                        if (due.CD_RECINTO_DESPACHO == due.CD_RECINTO_EMBARQUE)
                        {
                            //Se for verifica se houve confirmação do depósito do container
                            //Verifica se foi depositado em redex.
                            if (dadosDUE.DT_DEPOSITO_REDEX != null && due.DT_DIVERGENCIA_RECINTO == null)
                            {
                                //Caso tenha sido depositado em redex, avisa os responsáveis que a DUE precisa ser alterada.
                                due.DT_DIVERGENCIA_RECINTO = DateTime.Now;
                                db.SaveChanges();
                                //Avisar por email que houve divergencia
                                //Avisar analista que abriu o processo
                                retornaAnalistaProcesso(idDUE, "D", dsSituacao, dtSituacao, dadosDUE);
                                //Envia para suporte também
                                // email.EnviaEmailDUE(strEmailSuporte, "DIVERGENCIA DE RECINTO DUE", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                                email.EnviaEmailDUE(strEmailDUE, "DIVERGENCIA DE RECINTO DUE", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                                if (strEmailDesembaraco != "")
                                {
                                    if (dadosDUE.CD_ORIGEM == 128)
                                        email.EnviaEmailDUE(strEmailDesembaraco, "DIVERGENCIA DE RECINTO DUE", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                                }
                            }

                        }
                        else
                        {
                            //Se já consta como Depositado envia email para Terminal
                            if (dadosDUE.DT_DEPOSITO_REDEX != null && dadosDUE.DS_EMAIL_RECINTO_DESPACHO != null && due.DT_ENTREGA_DESPACHO == null)
                            {
                                /*
                                string[] dsEmail = dadosDUE.DS_EMAIL_RECINTO_DESPACHO.Split(';');
                                if (dsEmail.Length > 0)
                                {
                                    for (int n = 0; n < dsEmail.Length; n++)
                                    {
                                        email.EnviaEmailTerminal(strEmailDesembaraco, "SOLICITA REMOÇÃO PARA TERMINAL DE EMBARQUE", due.CD_NUMERO_DUE, anexo);
                                    }

                                }
                                 */
                                //retornaAnalistaProcesso(idDUE, "E", dtSituacao, dadosDUE);

                                //due.DT_ENTREGA_DESPACHO = DateTime.Now;
                                //db.SaveChanges();
                            }
                        }
                        //Verifica se o terminal de embarque da DUE bate com o do processo
                        //RECIALFA recinto = db.RECIALFA.FirstOrDefault(x => x.STR_CODIGORECIALFA == cdRecintoEmbarque);

                        if (dadosDUE.CD_RECINTO_EMBARQUE_ENTIDADE != null)
                        {
                            if (dadosDUE.CD_RECINTO_EMBARQUE_ENTIDADE != dadosDUE.CD_RECINTO_EMBARQUE_PROCESSO)
                            {
                                email.EnviaEmailDUE(strEmailDUE, dsSituacao, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                                retornaAnalistaProcesso(idDUE, "D", dsSituacao, dtSituacao, dadosDUE);
                            }
                        }
                    }

                    if (cdRecintoEmbarque != due.CD_RECINTO_EMBARQUE && due.DT_DIVERGENCIA_RECINTO == null)
                    {
                        //Retornar dados completo da DUE/PROCESSO
                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();
                        //Caso tenha sido depositado em redex, avisa os responsáveis que a DUE precisa ser alterada.
                        due.DT_DIVERGENCIA_RECINTO = DateTime.Now;
                        db.SaveChanges();
                        //Avisar por email que houve divergencia
                        //Avisar analista que abriu o processo
                        //retornaAnalistaProcesso(idDUE, "D", dtSituacao, dadosDUE);
                        //Envia para suporte também
                        //email.EnviaEmailDUE(strEmailSuporte, "DIVERGENCIA DE RECINTO DE EMBARQUE DUE", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        email.EnviaEmailDUE(strEmailDUE, dsSituacao, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);

                    }
                    //Desembaraçado pronto para embarque
                    if (idSituacao == 40 && idBloqueio == 2 && due.DT_DESEMBARACO == null)
                    {
                        due.DT_DESEMBARACO = dtSituacao;

                        db.SaveChanges();
                        //Retornar dados completo da DUE/PROCESSO
                        List<camposDUE> dadosDUE = retornaDUE(idDUE, icContigente);
                        if (due.CD_PROCESSO != null)
                        {
                            int cd_processo = (int)due.CD_PROCESSO;

                            //email.EnviaEmailDUE(strEmailSuporte, "COMPLETAMENTE DESEMBARAÇADA", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                            if (strEmailDesembaraco != "")
                            {
                                if (dadosDUE.FirstOrDefault().CD_ORIGEM == 128)
                                    email.EnviaEmailDUE(strEmailDesembaraco, dsSituacao, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE.FirstOrDefault());
                            }

                            //Se não existir outra DUE no processo pendente então gera o follow-up
                            DataBase.DUE dueAux = db.DUE.FirstOrDefault(x => x.CD_PROCESSO == cd_processo && x.CD_DUE != idDUE && x.DT_CANCELADO == null && ((x.IC_STATUS_PARA_ENVIO_TRANSMISSAO != 40) || (x.IC_STATUS_PARA_ENVIO_TRANSMISSAO == 40 && x.IC_BLOQUEIO == 1)));
                            if (dueAux == null)
                            {
                                //Atualiza o status dos containers do processo 
                                atualizaStatusProcesso(due.CD_DUE, 1);
                                insereFollowUpDUE(due.CD_DUE, 1, DateTime.Now, "D");
                                //ENVIAR E-MAIL PARA TERMINAL DE EMBARQUE QUE A DUE JÁ ESTÁ DESEMBARAÇADA
                                if (dadosDUE.FirstOrDefault().DT_DEPOSITO_TERMINAL_EMBARQUE != null && icSituacaoCarga == 0 && due.DT_ENTREGA_DESPACHO == null)
                                {
                                    /*
                                    string[] dsEmail = dadosDUE.DS_EMAIL_RECINTO_EMBARQUE.Split(';');
                                    if (dsEmail.Length > 0)
                                    {
                                        for (int n = 0; n < dsEmail.Length; n++)
                                        {
                                            email.EnviaEmailTerminal(strEmailDesembaraco, "CONFIRMAÇÃO DE DESEMBARAÇO", due.CD_NUMERO_DUE, anexo);
                                        }

                                    }
                                     */
                                    //due.DT_ENTREGA_DESPACHO = DateTime.Now;
                                    //db.SaveChanges();
                                }
                                if (icSituacaoCarga == 1 && dadosDUE.FirstOrDefault().DT_DEPOSITO_TERMINAL_EMBARQUE == null && due.DT_ENTREGA_DESPACHO == null)
                                {
                                    /*
                                    string[] dsEmail = dadosDUE.DS_EMAIL_RECINTO_EMBARQUE.Split(';');
                                    if (dsEmail.Length > 0)
                                    {
                                        for (int n = 0; n < dsEmail.Length; n++)
                                        {
                                            email.EnviaEmailTerminal(strEmailDesembaraco, "CONFIRMAÇÃO DE DESEMBARAÇO", due.CD_NUMERO_DUE, anexo);
                                        }

                                    }
                                    */
                                    /*
                                    var _proreservacontainer = (from prc in db.PROCESSORESERVACONTAINER
                                                                join pr in db.PROCESSORESERVA on prc.CD_PROCESSORESERVA equals pr.CD_PROCESSORESERVA
                                                                where pr.CD_PROCESSO == cd_processo
                                                                select new { CD_PROCESSO = pr.CD_PROCESSO, CD_CONTAINER = prc.CD_CONTAINER, CD_PROCESSORESERVACONTAINER = prc.CD_PROCESSORESERVACONTAINER }).ToList();
                                    if (_proreservacontainer != null)
                                    {
                                
                                        foreach (var conteudo in _proreservacontainer)
                                        {
                                            int cd_processoreservacontainer = conteudo.CD_PROCESSORESERVACONTAINER;
                                            int cd_container = conteudo.CD_CONTAINER;

                                            PROCESSORESERVACONTAINER _Container = db.PROCESSORESERVACONTAINER.SingleOrDefault(x => x.CD_PROCESSORESERVACONTAINER == cd_processoreservacontainer);
                                            _Container.DT_DEPOSITO_TERM_EMBARQUE = dtSituacao;
                                            db.SaveChanges();
                                            InsereFollowUpProcesso(cd_processo, 43, 1, dtSituacao);
                                    
                                        }
                                
                                    }

                                    due.DT_ENTREGA_DESPACHO = dtSituacao;

                                    db.SaveChanges();
                                    //Marca no Processo despacho depositado .
                                     */

                                }
                            }
                            if (dadosDUE.FirstOrDefault().CD_RECINTO_EMBARQUE_ENTIDADE != null)
                            {
                                if (dadosDUE.FirstOrDefault().CD_RECINTO_EMBARQUE_ENTIDADE != dadosDUE.FirstOrDefault().CD_RECINTO_EMBARQUE_PROCESSO)
                                {
                                    email.EnviaEmailDUE(strEmailDUE, dsSituacao, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE.FirstOrDefault());
                                    retornaAnalistaProcesso(idDUE, "D", dsSituacao, dtSituacao, dadosDUE.FirstOrDefault());
                                }
                            }
                        }

                    }


                    //Desembaraçada com Bloqueio, enviar email avisando dessa DUE
                    if (idSituacao == 40 && idBloqueio == 1 && due.DT_BLOQUEIO_ADM == null)
                    {
                        due.DT_BLOQUEIO_ADM = dtSituacao;
                        db.SaveChanges();

                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();

                        //Envia para suporte também
                        //email.EnviaEmailDUE(strEmailSuporte, "DUE COM BLOQUEIO ADM", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        //email.EnviaEmailDUE(strEmailDUE, "DUE COM BLOQUEIO ADM", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        if (strEmailDesembaraco != "")
                        {
                            if (dadosDUE.CD_ORIGEM == 128)
                                email.EnviaEmailDUE(strEmailDesembaraco, dsSituacao, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        }

                        //
                    }
                    //Caiu em canal laranja ou vermelho, enviar email avisando.
                    if (idSituacao == 21 && due.DT_CANAL_VERMELHO == null)
                    {
                        due.DT_CANAL_VERMELHO = dtSituacao;

                        db.SaveChanges();

                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();

                        int cd_processo = (int)due.CD_PROCESSO;
                        insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "V");


                        email.EnviaEmailDUE(emailDiretoria, dsSituacao, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        //Envia para suporte também
                        //email.EnviaEmailDUE(strEmailSuporte, "CANAL VERMELHO", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        //if (strEmailDesembaraco != "")
                        //{
                        //if (dadosDUE.CD_ORIGEM == 128)
                        //email.EnviaEmailDUE("felipe@mdlcomex.com.br", "CANAL VERMELHO", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        //email.EnviaEmailDUE("sarah@mdlcomex.com.br", "CANAL VERMELHO", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        //}

                        //Avisar analista que abriu o processo
                        // retornaAnalistaProcesso(idDUE, "V", dtSituacao, dadosDUE);

                    }
                    if (idSituacao == 30 && due.DT_ANALISE_FISCAL == null)
                    {
                        due.DT_ANALISE_FISCAL = dtSituacao;

                        bool bCanalVermelho = false;
                        if (due.DT_CANAL_VERMELHO == null)
                        {
                            due.DT_CANAL_VERMELHO = dtSituacao;
                            bCanalVermelho = true;

                        }
                        db.SaveChanges();

                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();


                        if (bCanalVermelho)
                        {
                            insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "V");

                            email.EnviaEmailDUE(emailDiretoria, dsSituacao, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);

                        }

                        insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "F");

                        int cd_processo = (int)due.CD_PROCESSO;
                        //insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "V");

                        // ISIDRO - 07 - 11 - 2018
                        //email.EnviaEmailDUE(strEmailSuporte, "EM ANALISE FISCAL", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        //email.EnviaEmailDUE(strEmailDUE, "EM ANALISE FISCAL", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);

                        if (strEmailDesembaraco != "")
                        {
                            if (dadosDUE.CD_ORIGEM == 128)
                                email.EnviaEmailDUE(strEmailDesembaraco, dsSituacao, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        }

                    }
                    if (idSituacao == 81 && due.DT_EXPIRACAO_PRAZO == null)
                    {
                        due.DT_EXPIRACAO_PRAZO = dtSituacao;
                        due.DT_CANCELADO = dtSituacao;
                        due.CD_USUARIO_CANCELOU = 1;

                        db.SaveChanges();

                        /*********************** EXCLUIR EXTRATO REGISTRADO E AVERBADO ********************************************/

                        var lstDocumento = (from doc in db.TBL_DOCUMENTO
                                            where doc.CD_DUE == idDUE && (doc.CD_TIPO_DOCUMENTO == 18 || doc.CD_TIPO_DOCUMENTO == 20)
                                            select new listaDocumentos
                                            {
                                                CD_DOCUMENTO = doc.CD_DOCUMENTO,
                                                DS_URL_DOCUMENTO = doc.DS_URL_DOCUMENTO
                                            }).ToList();

                        foreach (var itemDoc in lstDocumento)
                        {
                            string dsURLDocumento = itemDoc.DS_URL_DOCUMENTO;

                            try
                            {
                                ImpersonateUser ui = new ImpersonateUser();
                                ui.Impersonate(@"SRV-SIGA", "Administrator", "Tecnoponta2008");

                                string nmCaminhoDocumento = ConfigurationSettings.AppSettings["nmCaminhoDocumento"].ToString();
                                string nmCaminhoCompartilhado = ConfigurationSettings.AppSettings["nmCaminhoCompartilhado"].ToString();

                                string dsURLDocumentoCompartilhadoDUE = dsURLDocumento.Replace(nmCaminhoDocumento, nmCaminhoCompartilhado);
                                if (System.IO.File.Exists(dsURLDocumentoCompartilhadoDUE))
                                {
                                    System.IO.File.Delete(dsURLDocumentoCompartilhadoDUE);
                                }
                            }
                            catch (Exception ex)
                            {
                                //email.EnviaEmailErro("fabricioisidro@mdlcomex.com.br", "Erro ao remover o extrato - Robo DUE", "Erro ao remover o extrato da DUE: " + idDUE.ToString());
                            }

                            TBL_DOCUMENTO removerDoc = db.TBL_DOCUMENTO.SingleOrDefault(x => x.CD_DOCUMENTO == itemDoc.CD_DOCUMENTO);
                            db.TBL_DOCUMENTO.Remove(removerDoc);
                            db.SaveChanges();
                        }
                        /*********************** EXCLUIR EXTRATO REGISTRADO ********************************************/

                        insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "P");
                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();

                        int cd_processo = (int)due.CD_PROCESSO;
                        //insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "V");
                        //email.EnviaEmailDUE(strEmailSuporte, "VENCIDA POR EXPIRAÇÃO DE PRAZO", dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        email.EnviaEmailDUE(strEmailDUE, dsSituacao, dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        //Avisar analista que abriu o processo
                        retornaAnalistaProcesso(idDUE, "P", dsSituacao, dtSituacao, dadosDUE);
                        //Marca o status 2 para DUE EXPIRADA
                        SelecionaProcessoStatus(idDUE);


                    }

                    if ((idSituacao == 80 || idSituacao == 82 || idSituacao == 83 || idSituacao == 86) && due.DT_CANCELADO == null)
                    {
                        due.DT_CANCELADO = dtSituacao;
                        due.CD_USUARIO_CANCELOU = 1;
                        db.SaveChanges();

                        /*********************** EXCLUIR EXTRATO REGISTRADO E AVERBADO ********************************************/

                        var lstDocumento = (from doc in db.TBL_DOCUMENTO
                                            where doc.CD_DUE == idDUE && (doc.CD_TIPO_DOCUMENTO == 18 || doc.CD_TIPO_DOCUMENTO == 20)
                                            select new listaDocumentos
                                            {
                                                CD_DOCUMENTO = doc.CD_DOCUMENTO,
                                                DS_URL_DOCUMENTO = doc.DS_URL_DOCUMENTO
                                            }).ToList();

                        foreach (var itemDoc in lstDocumento)
                        {
                            string dsURLDocumento = itemDoc.DS_URL_DOCUMENTO;

                            try
                            {
                                ImpersonateUser ui = new ImpersonateUser();
                                ui.Impersonate(@"SRV-SIGA", "Administrator", "Tecnoponta2008");

                                string nmCaminhoDocumento = ConfigurationSettings.AppSettings["nmCaminhoDocumento"].ToString();
                                string nmCaminhoCompartilhado = ConfigurationSettings.AppSettings["nmCaminhoCompartilhado"].ToString();

                                string dsURLDocumentoCompartilhadoDUE = dsURLDocumento.Replace(nmCaminhoDocumento, nmCaminhoCompartilhado);
                                if (System.IO.File.Exists(dsURLDocumentoCompartilhadoDUE))
                                {
                                    System.IO.File.Delete(dsURLDocumentoCompartilhadoDUE);
                                }
                            }
                            catch (Exception ex)
                            {
                                // email.EnviaEmailErro("fabricioisidro@mdlcomex.com.br", "Erro ao remover o extrato - Robo DUE", "Erro ao remover o extrato da DUE: " + idDUE.ToString());
                            }

                            TBL_DOCUMENTO removerDoc = db.TBL_DOCUMENTO.SingleOrDefault(x => x.CD_DOCUMENTO == itemDoc.CD_DOCUMENTO);
                            db.TBL_DOCUMENTO.Remove(removerDoc);
                            db.SaveChanges();
                        }
                        /*********************** EXCLUIR EXTRATO REGISTRADO ********************************************/


                        insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "C");
                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();

                        int cd_processo = (int)due.CD_PROCESSO;
                        //insereFollowUpDUE(due.CD_DUE, 1, dtSituacao, "V");
                        email.EnviaEmailDUE(strEmailSuporte, dsSituacao + " " + idSituacao.ToString(), dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        email.EnviaEmailDUE(strEmailDUE, dsSituacao + idSituacao.ToString(), dtSituacao, due.CD_NUMERO_DUE, anexo, dadosDUE);
                        //Avisar analista que abriu o processo
                        retornaAnalistaProcesso(idDUE, "C", dsSituacao, dtSituacao, dadosDUE);


                    }//Grava a data de quando a DUE foi Averbada.
                    if (idSituacao == 70)
                    {
                        try
                        {
                            due.DT_ABERBADO = dtSituacao;
                            //string s = "";
                            //due.DS_SITUACAO = s.PadRight(205, ' ');
                            db.SaveChanges();
                            insereFollowUpDUE(idDUE, 1, dtSituacao, "A");
                            //Caso seja processo do Minerva envia a informação de averbada/carga completamente exportada.


                        }
                        catch (DbEntityValidationException e)
                        {

                            var x = e.EntityValidationErrors.ToList();
                            var n = x[0].ValidationErrors.ToList();
                            string erro = n[0].ErrorMessage;
                            //email.EnviaEmailErro("fabriciocardoso@mdlcomex.com.br;fabricioisidro@mdlcomex.com.br", "Erro inesperado ao tentar transmitir DUE Minerva", "Erro Inesperado: " + idDUE.ToString() + " <br >Mensagem: " + e.Message + "<br> InnerException: " + erro);

                        }

                    }
                    db.SaveChanges();

                }

            }
            else
            {
                PROCESSOS processo = db.PROCESSOS.FirstOrDefault(x => x.CD_PROCESSO == idDUE);

                if (processo != null)
                {
                    //Força atualizar status dos processos
                    //atualizaStatusProcesso2(processo.CD_PROCESSO, 1);
                    processo.IC_STATUS_DUE = idSituacao;

                    processo.IC_BLOQUEIO_DUE = idBloqueio;
                    processo.IC_CONTROLE_ADM_DUE = idAdm;
                    //Se DUE registrada e a mesma não foi 
                    DateTime dtTransmissao = (DateTime)processo.DT_REGISTRO_DUE;
                    dtTransmissao = dtTransmissao.AddMinutes(20);
                    //Desembaraçado pronto para embarque
                    if (idSituacao == 40 && idBloqueio == 2 && processo.DT_DESEMBARACO_DUE == null)
                    {
                        processo.DT_DESEMBARACO_DUE = dtSituacao;

                        db.SaveChanges();
                        //Retornar dados completo da DUE/PROCESSO
                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();


                        email.EnviaEmailDUE(strEmailSuporte, dsSituacao, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        if (strEmailDesembaraco != "")
                        {
                            if (dadosDUE.CD_ORIGEM == 128)
                                email.EnviaEmailDUE(strEmailDesembaraco, dsSituacao, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        }


                        //Atualiza o status dos containers do processo 
                        atualizaStatusProcesso2(processo.CD_PROCESSO, 1);
                        InsereFollowUpProcesso(processo.CD_PROCESSO, 5, 1, DateTime.Now);

                    }


                    //Desembaraçada com Bloqueio, enviar email avisando dessa DUE
                    if (idSituacao == 40 && idBloqueio == 1 && processo.DT_BLOQUEIO_ADM == null)
                    {
                        processo.DT_BLOQUEIO_ADM = dtSituacao;
                        db.SaveChanges();

                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();

                        //Envia para suporte também
                        email.EnviaEmailDUE(strEmailSuporte, dsSituacao, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        email.EnviaEmailDUE(strEmailDUE, dsSituacao, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        if (strEmailDesembaraco != "")
                        {
                            //ENVIA E-MAIL PARA O PESSOAL DO DESEMBARAÇO SOMENTE QUANDO FOR SANTOS
                            if (dadosDUE.CD_ORIGEM == 128)
                                email.EnviaEmailDUE(strEmailDesembaraco, dsSituacao, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        }

                        //
                    }
                    //Caiu em canal laranja ou vermelho, enviar email avisando.
                    if (idSituacao == 21 && processo.DT_CANAL_VERMELHO == null)
                    {
                        processo.DT_CANAL_VERMELHO = dtSituacao;

                        db.SaveChanges();

                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();


                        InsereFollowUpProcesso(processo.CD_PROCESSO, 38, 1, dtSituacao);


                        email.EnviaEmailDUE(emailDiretoria, dsSituacao, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        //Envia para suporte também
                        email.EnviaEmailDUE(strEmailSuporte, dsSituacao, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        if (strEmailDesembaraco != "")
                        {
                            email.EnviaEmailDUE(strEmailDesembaraco, dsSituacao, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        }

                        //Avisar analista que abriu o processo
                        retornaAnalistaProcesso(idDUE, "V", dsSituacao, dtSituacao, dadosDUE);

                    }
                    if (idSituacao == 30 && processo.DT_ANALISE_FISCAL == null)
                    {
                        processo.DT_ANALISE_FISCAL = dtSituacao;

                        db.SaveChanges();
                        InsereFollowUpProcesso(processo.CD_PROCESSO, 77, 1, dtSituacao);
                        //camposDUE dadosDUE = retornaDUE(idDUE, icContigente);

                        //email.EnviaEmailDUE(strEmailSuporte, "EM ANALISE FISCAL", dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        //email.EnviaEmailDUE(strEmailDUE, "EM ANALISE FISCAL", dtSituacao, processo.NR_DUE, anexo, dadosDUE);

                        //if (strEmailDesembaraco != "")
                        //{
                        //    email.EnviaEmailDUE(strEmailDesembaraco, "EM ANALISE FISCAL", dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        //}

                    }
                    if (idSituacao == 81 && processo.DT_EXPIRACAO_PRAZO == null)
                    {
                        processo.DT_EXPIRACAO_PRAZO = dtSituacao;

                        db.SaveChanges();

                        InsereFollowUpProcesso(processo.CD_PROCESSO, 79, 1, dtSituacao);
                        camposDUE dadosDUE = retornaDUE(idDUE, icContigente).FirstOrDefault();



                        email.EnviaEmailDUE(strEmailSuporte, dsSituacao, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        email.EnviaEmailDUE(strEmailDUE, dsSituacao, dtSituacao, processo.NR_DUE, anexo, dadosDUE);
                        //Avisar analista que abriu o processo
                        retornaAnalistaProcesso(idDUE, "P", dsSituacao, dtSituacao, dadosDUE);
                    }
                    if (idSituacao == 70)
                    {
                        processo.DT_AVERBADO = dtSituacao;
                        db.SaveChanges();
                        InsereFollowUpProcesso(processo.CD_PROCESSO, 94, 1, dtSituacao);

                    }
                    db.SaveChanges();

                }
            }
            return idSituacao;
        }
        public List<camposDUE> retornaDadosProcesso(string nrOrdem)
        {

            var lstDUE = (from due in db.DUE

                          join p in db.PROCESSOS on due.CD_PROCESSO equals p.CD_PROCESSO

                          join cli in db.ENTIDADE on due.CD_EXPORTADOR equals cli.CD_ENTIDADE

                          join ge in db.GRUPOCLI_ENTIDADE on cli.CD_ENTIDADE equals ge.CD_ENTIDADE into geLeft
                          from geOri in geLeft.DefaultIfEmpty()

                          join g in db.GRUPOCLI on geOri.CD_GRUPOCLI equals g.CD_GRUPOCLI into gLeft
                          from gOri in gLeft.DefaultIfEmpty()

                          join usu in db.USUARIO_CA on due.CD_USUARIO_DUE equals usu.CD_USUARIO into usuLeft
                          from usuOri in usuLeft.DefaultIfEmpty()

                          join usut in db.USUARIO_CA on due.CD_USUARIO_TRANSMISSAO equals usut.CD_USUARIO into usutLeft
                          from usutOri in usutLeft.DefaultIfEmpty()

                          join usuR in db.USUARIO_CA on due.CD_USUARIO_RETIRICAR equals usuR.CD_USUARIO into usuRLeft
                          from usuROri in usuRLeft.DefaultIfEmpty()

                          join pr in db.PROCESSORESERVA on p.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                          from prOri in prLeft.DefaultIfEmpty()

                          join prc in db.PROCESSORESERVACONTAINER on prOri.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA into prcLeft
                          from prcOri in prcLeft.DefaultIfEmpty()

                          join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                          from resOri in resLeft.DefaultIfEmpty()

                          join portolocal in db.LOCAIS on resOri.CD_PORTO_ORIGEM equals portolocal.CD_LOCAL into portolocalLeft
                          from portolocalOri in portolocalLeft.DefaultIfEmpty()

                          join via in db.VIAGEMARMADOR on resOri.CD_VIAGEM_ARMADOR equals via.CD_VIAGEM_ARMADOR into viaLeft
                          from viaOri in viaLeft.DefaultIfEmpty()

                          join arm in db.ENTIDADE on viaOri.CD_ARMADOR equals arm.CD_ENTIDADE into armLeft
                          from armOri in armLeft.DefaultIfEmpty()

                          join term in db.ENTIDADE on viaOri.CD_TERMINAL_ATRACACAO equals term.CD_ENTIDADE into termLeft
                          from termOri in termLeft.DefaultIfEmpty()


                          join viagem in db.VIAGEM on viaOri.CD_VIAGEM equals viagem.CD_VIAGEM into viagemLeft
                          from viagemOri in viagemLeft.DefaultIfEmpty()

                          join nav in db.NAVIOS on viagemOri.CD_NAVIO equals nav.CD_NAVIO into navLeft
                          from navOri in navLeft.DefaultIfEmpty()

                          join localDespacho in db.UNIDRF on due.STR_CODIGOUNIDADERF_DESPACHO equals localDespacho.STR_CODIGOUNIDADERF into localDespachoLeft
                          from localDespachoOri in localDespachoLeft.DefaultIfEmpty()

                          join localEmbarque in db.UNIDRF on due.STR_CODIGOUNIDADERF_EMBARQUE equals localEmbarque.STR_CODIGOUNIDADERF into localEmbarqueLeft
                          from localEmbarqueOri in localEmbarqueLeft.DefaultIfEmpty()

                          join recintoDespacho in db.RECIALFA on due.CD_RECINTO_DESPACHO equals recintoDespacho.STR_CODIGORECIALFA into recintoDespachoLeft
                          from recintoDespachoOri in recintoDespachoLeft.DefaultIfEmpty()

                          join recintoEmbarque in db.RECIALFA on due.CD_RECINTO_EMBARQUE equals recintoEmbarque.STR_CODIGORECIALFA into recintoEmbarqueLeft
                          from recintoEmbarqueOri in recintoEmbarqueLeft.DefaultIfEmpty()

                          join formaExport in db.FORMA_EXPORTACAO_DUE on due.CD_FORMA_EXPORTACAO equals formaExport.CD_FORMA_EXPORTACAO


                          join termRedex in db.ENTIDADE on prcOri.CD_TERMINAL_REDEX == null ? 0 : prcOri.CD_TERMINAL_REDEX equals termRedex.CD_ENTIDADE into termRedexLeft
                          from termRedex in termRedexLeft.DefaultIfEmpty()
                              //join termEmb in db.ENTIDADE on viagemOri.CD_TERMINAL_ATRACACAO == null ? 0 : vaOri.CD_TERMINAL_ATRACACAO equals termEmb.CD_ENTIDADE into termEmbLeft
                              //from termEmbOri in termEmbLeft.DefaultIfEmpty()

                          where p.DS_REFERENCIA_CLIENTE == nrOrdem && (gOri.SG_ANALISTA == false || gOri.SG_ANALISTA == null)

                          select new camposDUE
                          {

                              CD_DUE = due.CD_DUE,
                              CD_PROCESSO = due.CD_PROCESSO,
                              CD_PROCESSORESERVA = prOri.CD_PROCESSORESERVA,
                              CD_RESERVA = resOri.CD_RESERVA,
                              NR_PROCESSO = p.CD_NUMERO_PROCESSO != null ? "M-" + p.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + p.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                              CD_GRUPOCLI = gOri.CD_GRUPOCLI,
                              SG_TIPO_DUE = due.SG_TIPO_DUE,
                              CD_NAVIO = navOri.CD_NAVIO,
                              NR_CHAVE_ACESSO = due.CD_CHAVE_ACESSO,
                              DS_NAVIO = navOri.NM_NAVIO,
                              DS_REFERENCIA = p.DS_REFERENCIA_CLIENTE,
                              DT_DEADLINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                              DT_ETA = viagemOri.DT_ETA,
                              DT_DEADLINE_DRAFT = prOri.DT_DEAD_LINE_DRAFT,

                              DS_TERMINAL_ATRACACAO = termOri.NM_FANTASIA_MINERVA != null ? termOri.NM_FANTASIA_MINERVA : termOri.NM_FANTASIA_ENTIDADE,
                              DS_BOOKING = resOri.CD_NUMERO_RESERVA,

                              DS_ARMADOR = armOri.NM_FANTASIA_ENTIDADE,
                              CD_NUMERO_DUE = due.CD_NUMERO_DUE,
                              CD_NUMERO_RUC = due.CD_NUMERO_RUC,
                              DT_DUE = due.DT_DUE,
                              DT_TRANSMISSAO = due.DT_TRANSMISSAO,
                              CD_USUARIO_DUE = due.CD_USUARIO_DUE,
                              CD_USUARIO_TRANSMISSAO = due.CD_USUARIO_TRANSMISSAO,
                              DT_DESEMBARACO = due.DT_DESEMBARACO == null ? due.DT_DESEMBARACO : due.DT_DESEMBARACO,
                              NR_CONTAINER = p.CD_PROCESSO != null ? FN_RETORNA_CONTAINER_PROCESSO(p.CD_PROCESSO) : "",
                              STR_CODIGOMOEDA = due.STR_CODIGOMOEDA,
                              DS_SITUACAO = due.DS_SITUACAO,
                              CD_EXPORTADOR = due.CD_EXPORTADOR,
                              DS_EXPORTADOR = cli.NM_FANTASIA_ENTIDADE,
                              NR_CNPJ = cli.CD_CNPJ_ENTIDADE,
                              CD_FORMA_EXPORTACAO = due.CD_FORMA_EXPORTACAO,
                              NM_FORMA_EXPORTACAO = formaExport.DS_FORMA_EXPORTACAO,
                              STR_CODIGOUNIDADERF_DESPACHO = due.STR_CODIGOUNIDADERF_DESPACHO,
                              CD_RECINTO_DESPACHO = due.CD_RECINTO_DESPACHO,
                              IC_RECINTO_ADUANEIRO_DESPACHO = due.IC_RECINTO_ADUANEIRO_DESPACHO,

                              STR_CODIGOUNIDADERF_EMBARQUE = due.STR_CODIGOUNIDADERF_EMBARQUE,
                              CD_RECINTO_EMBARQUE = due.CD_RECINTO_EMBARQUE,

                              IC_RECINTO_ADUANEIRO_EMBARQUE = due.IC_RECINTO_ADUANEIRO_EMBARQUE,
                              IC_EMBUTIDO = due.SG_FRETE_INTERNACIONAL_EMBUTIDO,
                              DS_REFERENCIA_ENDERECO = due.DS_REFERENCIA_ENDERECO,
                              DS_INFORMACOES_COMPLEMENTARES = due.DS_INFORMACOES_COMPLEMENTARES,
                              CD_VIA_TRANSPORTE_ESPECIAL = due.CD_VIA_TRANSPORTE_ESPECIAL,
                              VL_FRETE_INTERNACIONAL = due.VL_FRETE_INTERNACIONAL,

                              VL_DESCONTO = due.VL_DESCONTO,
                              IC_STATUS_PARA_ENVIO_TRANSMISSAO = due.IC_STATUS_PARA_ENVIO_TRANSMISSAO,
                              SG_FRETE_INTERNACIONAL_EMBUTIDO = due.SG_FRETE_INTERNACIONAL_EMBUTIDO,
                              SG_SEGURO_INTERNACIONAL_EMBUTIDO = due.SG_SEGURO_INTERNACIONAL_EMBUTIDO,
                              VL_SEGURO = due.VL_SEGURO,
                              NM_DESPACHO = localDespachoOri.STR_CODIGOUNIDADERF + " - " + localDespachoOri.STR_NOMEUNIDADERF,
                              NM_EMBARQUE = localEmbarqueOri.STR_CODIGOUNIDADERF + " - " + localEmbarqueOri.STR_NOMEUNIDADERF,
                              NM_RECINTO_DESPACHO = recintoDespachoOri.STR_CODIGORECIALFA + " - " + recintoDespachoOri.STR_DESCRICAO,
                              NM_RECINTO_EMBARQUE = recintoEmbarqueOri.STR_CODIGORECIALFA + " - " + recintoEmbarqueOri.STR_DESCRICAO,
                              NM_USUARIO = usuOri.NM_USUARIO,
                              NM_USUARIO_TRANSMISSAO = usutOri.NM_USUARIO,
                              NM_USUARIO_RETIFICACAO = usuROri.NM_USUARIO,
                              DS_ARQUIVO_XML = due.DS_ARQUIVO_XML,
                              //DT_DEPOSITO_REDEX = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA && prc.DT_REDEX != null select new { prc.DT_REDEX }).FirstOrDefault().DT_REDEX,
                              //DT_DEPOSITO_TERMINAL_EMBARQUE = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA && prc.DT_DEPOSITO_TERM_EMBARQUE != null select new { prc.DT_DEPOSITO_TERM_EMBARQUE }).FirstOrDefault().DT_DEPOSITO_TERM_EMBARQUE,
                              DT_DEPOSITO_REDEX = prcOri.DT_REDEX,
                              DT_DEPOSITO_TERMINAL_EMBARQUE = prcOri.DT_DEPOSITO_TERM_EMBARQUE,

                              DS_EMAIL_RECINTO_DESPACHO = recintoDespachoOri.DS_EMAIL_RECINTO,
                              DS_EMAIL_RECINTO_EMBARQUE = recintoEmbarqueOri.DS_EMAIL_RECINTO,
                              DT_CANAL_VERMELHO = due.DT_CANAL_VERMELHO,
                              DS_ORIGEM = portolocalOri.NM_CIDADE,
                              CD_ORIGEM = portolocalOri.CD_LOCAL,
                              CD_RECINTO_EMBARQUE_ENTIDADE = recintoEmbarqueOri.CD_ENTIDADE,
                              CD_RECINTO_EMBARQUE_PROCESSO = viaOri.CD_TERMINAL_ATRACACAO,
                              DT_SAIDA_NAVIO = viaOri.DT_DESATRACACAO,
                              DT_AVERBADO = due.DT_ABERBADO,
                              //NM_TERMINAL_REDEX = (from prc in db.PROCESSORESERVACONTAINER join ex in db.ENTIDADE on prc.CD_TERMINAL_REDEX equals ex.CD_ENTIDADE where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { ex.NM_FANTASIA_ENTIDADE }).FirstOrDefault().NM_FANTASIA_ENTIDADE,
                              NM_TERMINAL_REDEX = termRedex.NM_FANTASIA_MINERVA == null ? termRedex.NM_FANTASIA_ENTIDADE : termRedex.NM_FANTASIA_MINERVA,
                              DT_CRIACAO_BL = (from ev in db.PROCESSOEVENTO where p.CD_PROCESSO == ev.CD_PROCESSO && (ev.CD_EVENTO == 24 || ev.CD_EVENTO == 25 || ev.CD_EVENTO == 26 || ev.CD_EVENTO == 46) select ev.DT_PROCESSOEVENTO).FirstOrDefault(),


                              DS_TERMINAL_ATRACACAO_MINERVA = termOri.NM_FANTASIA_MINERVA,
                              //DT_TERMINAL_REDEX = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_REDEX }).FirstOrDefault().DT_REDEX,
                              DT_TERMINAL_REDEX = prcOri.DT_REDEX,
                              DT_EMBARQUE = prcOri.DT_EMBARQUE,
                              //DT_EMBARQUE = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_EMBARQUE }).FirstOrDefault().DT_EMBARQUE,
                              DT_TERMINAL_ATRACACAO = prcOri.DT_DEPOSITO_TERM_EMBARQUE,
                              //DT_TERMINAL_ATRACACAO = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_DEPOSITO_TERM_EMBARQUE }).FirstOrDefault().DT_DEPOSITO_TERM_EMBARQUE,

                              DT_CHEGADA_CSI = prcOri.DT_CHEGADA_CSI,
                              //DT_CHEGADA_CSI = (from prc in db.PROCESSORESERVACONTAINER where prOri.CD_PROCESSORESERVA == prc.CD_PROCESSORESERVA select new { prc.DT_CHEGADA_CSI }).FirstOrDefault().DT_CHEGADA_CSI,
                              DT_ENVIO_DOCS = p.DT_ENVIO_DOCS,
                              DS_ENVIO_DOCS = p.DS_ENVIO_DOCUMENTO,

                              DT_ENVIO_COURRIER = p.DT_ENVIO_COURIER,
                              DS_COURRIER = p.DS_COUREIR,
                              NR_COURRIER = p.NR_RASTREIO,
                              NR_BL = p.CD_NUMERO_BL_REAL,
                              NR_CSI = FN_RETORNA_CSI_PROCESSO(prOri.CD_PROCESSORESERVA),
                              DT_BL_REAL = p.DT_ORIGINAL_BL
                          }).ToList();

            return lstDUE;
        }
    }
}
