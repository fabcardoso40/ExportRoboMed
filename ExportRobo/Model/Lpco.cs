using System;
using System.Collections.Generic;
using System.Data.Objects.DataClasses;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ExportRobo.DataBase;
using RestSharp;

namespace ExportRobo.Model
{
    class Lpco : Geral
    {
        Model1Container db = new Model1Container();

        [EdmFunction("Store", "FN_RETORNA_CONTAINER_PROCESSO")]
        public static string FN_RETORNA_CONTAINER_PROCESSO(int CD_PROCESSO_RESERVA)
        {
            throw new NotSupportedException("Direct calls are not supported;");
        }

        [EdmFunction("Store.Store", "FN_RETORNA_NUMERO_LPCO")]
        public static string FN_RETORNA_NUMERO_LPCO(int? CD_PROCESSORESERVACONTAINER)
        {

            throw new NotSupportedException("Direct calls are not supported;");
        }

        public class listaProcessoContainerLPCO
        {
            public int? CD_PROCESSORESERVACONTAINER { get; set; }
            public int? CD_PROCESSORESERVA { get; set; }


        }

        public class camposLPCO
        {

            public int CD_DUE_NF_LPCO { get; set; }
            public DateTime? dt_registro { get; set; }
            public string NR_PROCESSO { get; set; }
            public string NM_EXPORTADOR { get; set; }
            public string DS_REFERENCIA { get; set; }
            public string NM_ORIGEM { get; set; }


            public string nr_lpco { get; set; }
            public string IC_STATUS_LPCO { get; set; }
            public string nr_container { get; set; }
            public DateTime? DT_DEADLINE_DRAFT { get; set; }
            public DateTime? DT_DEADLINE_CARGA { get; set; }
            public string nr_csi { get; set; }
            public string nr_lacre { get; set; }
            public string ds_unidade_vigiagro { get; set; }
            public string ds_situacao_especial { get; set; }
            public int? CD_DUE { get; set; }
            public int CD_NF { get; set; }
            public string NR_DUE { get; set; }
            public string NR_RUC { get; set; }
            public int IC_CONTINGENCIA { get; set; }

            public string NM_PORTO_ORIGEM { get; set; }
        }

        public class retornoLPCO
        {
            public string dataEvento { get; set; }
            public string numeroLPCO { get; set; }
            public string justificativa { get; set; }
            public novaSituacao novaSituacao { get; set; }
        }
        public class novaSituacao
        {
            public string id { get; set; }
            public string descricao { get; set; }
        }

        public List<camposLPCO> retornaDadosLPCODeadLine(string nrLpco)
        {
            DateTime dtInicio = DateTime.Now.AddDays(1);

            var dsLPCO = (from lpco in db.DUE_NF_LPCO
                          join n in db.DUE_NF on lpco.CD_DUE_NF_LPCO equals n.CD_DUE_NF_LPCO
                          join due in db.DUE on n.CD_DUE equals due.CD_DUE
                          join unidv in db.UNIDVIGIAGRO on lpco.CD_UNIDADE_VIGIAGRO equals unidv.CD_UNIDADE
                          join uso in db.LPCO_USO_PROPOSTO on lpco.CD_USUO_PROPOSTO equals uso.CD_PROPOSTO
                          join p in db.PROCESSOS on due.CD_PROCESSO equals p.CD_PROCESSO into pLeft
                          from pOri in pLeft.DefaultIfEmpty()
                          join e in db.ENTIDADE on pOri.CD_CLIENTE equals e.CD_ENTIDADE into eLeft
                          from eOri in eLeft.DefaultIfEmpty()
                          join pr in db.PROCESSORESERVA on pOri.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                          from prOri in prLeft.DefaultIfEmpty()
                          join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                          from resOri in resLeft.DefaultIfEmpty()
                          join prc in db.PROCESSORESERVACONTAINER on n.CD_PROCESSORESERVACONTAINER equals prc.CD_PROCESSORESERVACONTAINER
                          join c in db.CONTAINER on prc.CD_CONTAINER equals c.CD_CONTAINER into cLeft
                          from cOri in cLeft.DefaultIfEmpty()
                          where lpco.IC_SITUACAO != "DEFERIDO" && lpco.IC_SITUACAO != "CANCELADO" && lpco.IC_SITUACAO != "VENCIDO" && lpco.IC_SITUACAO != "ANULADO_REVOGADO" &&
                          (prOri.DT_DEAD_LINE_CONTAINER <= dtInicio)

                          select new camposLPCO
                          {
                              CD_DUE_NF_LPCO = lpco.CD_DUE_NF_LPCO,
                              dt_registro = lpco.DT_REGISTRO_LPCO,
                              NR_PROCESSO = pOri.CD_NUMERO_PROCESSO != null ? "M-" + pOri.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + pOri.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                              NM_EXPORTADOR = eOri.NM_FANTASIA_ENTIDADE,
                              DS_REFERENCIA = pOri.DS_REFERENCIA_CLIENTE,
                              nr_lpco = lpco.NR_LPCO,
                              IC_STATUS_LPCO = lpco.IC_SITUACAO,
                              nr_container = cOri.CD_NUMERO_CONTAINER,
                              DT_DEADLINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                              DT_DEADLINE_DRAFT = prOri.DT_DEAD_LINE_DRAFT,
                              nr_csi = lpco.NR_CSI == null ? prc.NR_CSI : lpco.NR_CSI,

                              nr_lacre = lpco.NR_LACRE_SIF,
                              ds_unidade_vigiagro = unidv.DS_UNIDADE,
                              ds_situacao_especial = uso.DS_PROPOSTO

                          });
            if (nrLpco != "")
            {
                dsLPCO = dsLPCO.Where(x => x.nr_lpco == nrLpco);
            }

            return dsLPCO.ToList();
        }
        public List<camposDUEPesquisa> retornaConsultaLPCOWebHooks()
        {

            var lstWeb = (from hist in db.LOG_NOTICACAO_LPCO
                          where hist.DT_ATUALIZADO == null
                          orderby hist.DT_LOG
                          select new camposDUEPesquisa
                          {
                              CD_DUE = hist.ID_LOG,
                              DS_INCOMING = hist.DS_MENSAGEM
                          }).ToList();

            return lstWeb;

        }

        public List<camposLPCO> retornaDadosLPCO(string nrLpco)
        {
            //DateTime dtInicio = DateTime.Now.AddDays(1);
            List<camposLPCO> listaDUEProcesso = new List<camposLPCO>();

            IQueryable<camposLPCO> dsLPCO = Enumerable.Empty<camposLPCO>().AsQueryable();
            IQueryable<camposLPCO> lstDUEProcesso = Enumerable.Empty<camposLPCO>().AsQueryable();
            if (!string.IsNullOrEmpty(nrLpco))
            {
                dsLPCO = (from lpco in db.DUE_NF_LPCO
                          join n in db.DUE_NF on lpco.CD_DUE_NF_LPCO equals n.CD_DUE_NF_LPCO
                          join due in db.DUE on n.CD_DUE equals due.CD_DUE
                          join unidv in db.UNIDVIGIAGRO on lpco.CD_UNIDADE_VIGIAGRO equals unidv.CD_UNIDADE
                          join uso in db.LPCO_USO_PROPOSTO on lpco.CD_USUO_PROPOSTO equals uso.CD_PROPOSTO
                          join p in db.PROCESSOS on due.CD_PROCESSO equals p.CD_PROCESSO into pLeft
                          from pOri in pLeft.DefaultIfEmpty()
                          join e in db.ENTIDADE on pOri.CD_CLIENTE equals e.CD_ENTIDADE into eLeft
                          from eOri in eLeft.DefaultIfEmpty()
                          join pr in db.PROCESSORESERVA on pOri.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                          from prOri in prLeft.DefaultIfEmpty()
                          join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                          from resOri in resLeft.DefaultIfEmpty()
                          join prc in db.PROCESSORESERVACONTAINER on n.CD_PROCESSORESERVACONTAINER equals prc.CD_PROCESSORESERVACONTAINER into prcLeft
                          from prcOri in prcLeft.DefaultIfEmpty()
                          join c in db.CONTAINER on prcOri.CD_CONTAINER equals c.CD_CONTAINER into cLeft
                          from cOri in cLeft.DefaultIfEmpty()
                          where lpco.NR_LPCO == nrLpco

                          select new camposLPCO
                          {
                              CD_DUE_NF_LPCO = lpco.CD_DUE_NF_LPCO,
                              dt_registro = lpco.DT_REGISTRO_LPCO,
                              NR_PROCESSO = pOri.CD_NUMERO_PROCESSO != null ? "M-" + pOri.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + pOri.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                              NM_EXPORTADOR = eOri.NM_FANTASIA_ENTIDADE,
                              DS_REFERENCIA = pOri.DS_REFERENCIA_CLIENTE,
                              nr_lpco = lpco.NR_LPCO,
                              IC_STATUS_LPCO = lpco.IC_SITUACAO,
                              nr_container = cOri.CD_NUMERO_CONTAINER,
                              DT_DEADLINE_DRAFT = prOri.DT_DEAD_LINE_DRAFT,
                              DT_DEADLINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                              nr_csi = lpco.NR_CSI == null ? prcOri.NR_CSI : lpco.NR_CSI,
                              nr_lacre = lpco.NR_LACRE_SIF,
                              ds_unidade_vigiagro = unidv.DS_UNIDADE,
                              ds_situacao_especial = uso.DS_PROPOSTO,
                              NR_DUE = due.CD_NUMERO_DUE,
                              NR_RUC = due.CD_NUMERO_RUC,
                              IC_CONTINGENCIA = 0
                          });

                listaDUEProcesso.AddRange(dsLPCO.ToList());

                /*lstDUEProcesso = (from p in db.PROCESSOS
                                  join e in db.ENTIDADE on p.CD_CLIENTE equals e.CD_ENTIDADE into eLeft
                                  from eOri in eLeft.DefaultIfEmpty()
                                  join pr in db.PROCESSORESERVA on p.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                                  from prOri in prLeft.DefaultIfEmpty()
                                  join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                                  from resOri in resLeft.DefaultIfEmpty()
                                  join prc in db.PROCESSORESERVACONTAINER on prOri.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA into prcLeft
                                  from prcOri in prcLeft.DefaultIfEmpty()
                                  join c in db.CONTAINER on prcOri.CD_CONTAINER equals c.CD_CONTAINER into cLeft
                                  from cOri in cLeft.DefaultIfEmpty()
                                  //where prcOri.NR_LPCO == nrLpco
                                  */
                lstDUEProcesso = (from v in db.VW_LISTA_CONTAINER_LPCO_ROBO_EXP
                                  select new camposLPCO
                                  {
                                      CD_DUE_NF_LPCO = v.CD_PROCESSORESERVACONTAINER,
                                      dt_registro = v.DT_REGISTRO_LPCO,
                                      NR_PROCESSO = v.NR_PROCESSO,
                                      NM_EXPORTADOR = v.NM_EXPORTADOR,
                                      DS_REFERENCIA = v.DS_REFERENCIA,
                                      // nr_lpco = prcOri.NR_LPCO,
                                      nr_lpco = v.NR_LPCO,
                                      IC_STATUS_LPCO = v.IC_STATUS_LPCO,
                                      nr_container = v.NR_CONTAINER,
                                      DT_DEADLINE_DRAFT = v.DT_DEADLINE_DRAFT,
                                      DT_DEADLINE_CARGA = v.DT_DEADLINE_CARGA,
                                      nr_csi = v.NR_CSI,
                                      nr_lacre = null,
                                      ds_unidade_vigiagro = null,
                                      ds_situacao_especial = null,
                                      NR_DUE = v.NR_DUE,
                                      NR_RUC = v.NR_RUC,
                                      IC_CONTINGENCIA = 1
                                  });

                lstDUEProcesso = lstDUEProcesso.Where(x => x.nr_lpco.Contains(nrLpco));


                listaDUEProcesso.AddRange(lstDUEProcesso.ToList());

            }
            else
            {
                dsLPCO = (from lpco in db.DUE_NF_LPCO
                          join n in db.DUE_NF on lpco.CD_DUE_NF_LPCO equals n.CD_DUE_NF_LPCO
                          join due in db.DUE on n.CD_DUE equals due.CD_DUE
                          join unidv in db.UNIDVIGIAGRO on lpco.CD_UNIDADE_VIGIAGRO equals unidv.CD_UNIDADE
                          join uso in db.LPCO_USO_PROPOSTO on lpco.CD_USUO_PROPOSTO equals uso.CD_PROPOSTO
                          join p in db.PROCESSOS on due.CD_PROCESSO equals p.CD_PROCESSO into pLeft
                          from pOri in pLeft.DefaultIfEmpty()
                          join e in db.ENTIDADE on pOri.CD_CLIENTE equals e.CD_ENTIDADE into eLeft
                          from eOri in eLeft.DefaultIfEmpty()
                          join pr in db.PROCESSORESERVA on pOri.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                          from prOri in prLeft.DefaultIfEmpty()
                          join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                          from resOri in resLeft.DefaultIfEmpty()
                          join prc in db.PROCESSORESERVACONTAINER on n.CD_PROCESSORESERVACONTAINER equals prc.CD_PROCESSORESERVACONTAINER into prcLeft
                          from prcOri in prcLeft.DefaultIfEmpty()
                          join c in db.CONTAINER on prcOri.CD_CONTAINER equals c.CD_CONTAINER into cLeft
                          from cOri in cLeft.DefaultIfEmpty()
                          where lpco.NR_LPCO != null && lpco.NR_LPCO != "" && lpco.IC_SITUACAO != "DEFERIDO" && lpco.IC_SITUACAO != "CANCELADO" && lpco.IC_SITUACAO != "VENCIDO" && lpco.IC_SITUACAO != "ANULADO_REVOGADO" && lpco.IC_SITUACAO != "INDEFERIDO"

                          select new camposLPCO
                          {
                              CD_DUE_NF_LPCO = lpco.CD_DUE_NF_LPCO,
                              dt_registro = lpco.DT_REGISTRO_LPCO,
                              NR_PROCESSO = pOri.CD_NUMERO_PROCESSO != null ? "M-" + pOri.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + pOri.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                              NM_EXPORTADOR = eOri.NM_FANTASIA_ENTIDADE,
                              DS_REFERENCIA = pOri.DS_REFERENCIA_CLIENTE,
                              nr_lpco = lpco.NR_LPCO,
                              IC_STATUS_LPCO = lpco.IC_SITUACAO,
                              nr_container = cOri.CD_NUMERO_CONTAINER,
                              DT_DEADLINE_DRAFT = prOri.DT_DEAD_LINE_DRAFT,
                              DT_DEADLINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                              nr_csi = lpco.NR_CSI == null ? prcOri.NR_CSI : lpco.NR_CSI,
                              nr_lacre = lpco.NR_LACRE_SIF,
                              ds_unidade_vigiagro = unidv.DS_UNIDADE,
                              ds_situacao_especial = uso.DS_PROPOSTO,
                              NR_DUE = due.CD_NUMERO_DUE,
                              NR_RUC = due.CD_NUMERO_RUC,
                              IC_CONTINGENCIA = 0

                          });
                if (nrLpco != "")
                {
                    dsLPCO = dsLPCO.Where(x => x.nr_lpco == nrLpco);
                }

                listaDUEProcesso.AddRange(dsLPCO.ToList());

                /*stDUEProcesso = (from p in db.PROCESSOS
                                   join e in db.ENTIDADE on p.CD_CLIENTE equals e.CD_ENTIDADE into eLeft
                                   from eOri in eLeft.DefaultIfEmpty()
                                   join pr in db.PROCESSORESERVA on p.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                                   from prOri in prLeft.DefaultIfEmpty()
                                   join res in db.RESERVAS on pr.CD_RESERVA equals res.CD_RESERVA into resLeft
                                   from resOri in resLeft.DefaultIfEmpty()
                                   join prc in db.PROCESSORESERVACONTAINER on pr.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA into prcLeft
                                   from prcOri in prcLeft.DefaultIfEmpty()
                                   join c in db.CONTAINER on prc.CD_CONTAINER equals c.CD_CONTAINER into cLeft
                                   from cOri in cLeft.DefaultIfEmpty()
                                   where prcOri.NR_LPCO != null && prcOri.NR_LPCO != "" && prcOri.IC_SITUACAO_LPCO != "DEFERIDO" && prcOri.IC_SITUACAO_LPCO != "CANCELADO" && prcOri.IC_SITUACAO_LPCO != "VENCIDO" && prcOri.IC_SITUACAO_LPCO != "ANULADO_REVOGADO" && prcOri.IC_SITUACAO_LPCO != "INDEFERIDO"

                                 */

                lstDUEProcesso = (from v in db.VW_LISTA_CONTAINER_LPCO_ROBO_EXP
                                  select new camposLPCO
                                  {
                                      CD_DUE_NF_LPCO = v.CD_PROCESSORESERVACONTAINER,
                                      dt_registro = v.DT_REGISTRO_LPCO,
                                      NR_PROCESSO = v.NR_PROCESSO,
                                      NM_EXPORTADOR = v.NM_EXPORTADOR,
                                      DS_REFERENCIA = v.DS_REFERENCIA,
                                      //nr_lpco = prcOri.NR_LPCO,
                                      nr_lpco = v.NR_LPCO,
                                      IC_STATUS_LPCO = v.IC_STATUS_LPCO,
                                      nr_container = v.NR_CONTAINER,
                                      DT_DEADLINE_DRAFT = v.DT_DEADLINE_DRAFT,
                                      DT_DEADLINE_CARGA = v.DT_DEADLINE_CARGA,
                                      nr_csi = v.NR_CSI,
                                      nr_lacre = null,
                                      ds_unidade_vigiagro = null,
                                      ds_situacao_especial = null,
                                      NR_DUE = v.NR_DUE,
                                      NR_RUC = v.NR_RUC,
                                      IC_CONTINGENCIA = v.IC_CONTINGENCIA
                                  });

                if (nrLpco != "")
                {
                    lstDUEProcesso = lstDUEProcesso.Where(x => x.nr_lpco == nrLpco);
                }

                listaDUEProcesso.AddRange(lstDUEProcesso.ToList());
            }

            // dsLPCO = dsLPCO.Union(lstDUEProcesso);

            return listaDUEProcesso.Distinct().ToList();
        }

        public List<camposLPCO> retornaDadosLPCO_DUE(string nrLpco)
        {
            //DateTime dtInicio = DateTime.Now.AddDays(1);

            IQueryable<camposLPCO> dsLPCO = Enumerable.Empty<camposLPCO>().AsQueryable();
            //IQueryable<camposLPCO> lstDUEProcesso = Enumerable.Empty<camposLPCO>().AsQueryable();

            dsLPCO = (from lpco in db.DUE_NF_LPCO
                      join plopco in db.PROCESSO_DUE_NF_LPCO on lpco.CD_DUE_NF_LPCO equals plopco.CD_DUE_NF_LPCO

                      join n in db.DUE_NF on lpco.CD_DUE_NF_LPCO equals n.CD_DUE_NF_LPCO into nLeft
                      from n in nLeft.DefaultIfEmpty()
                      join due in db.DUE on n.CD_DUE equals due.CD_DUE into dueLeft
                      from due in dueLeft.DefaultIfEmpty()
                      join unidv in db.UNIDVIGIAGRO on lpco.CD_UNIDADE_VIGIAGRO equals unidv.CD_UNIDADE into unidvLeft
                      from unidv in unidvLeft.DefaultIfEmpty()
                      join uso in db.LPCO_USO_PROPOSTO on lpco.CD_USUO_PROPOSTO equals uso.CD_PROPOSTO into usoLeft
                      from uso in usoLeft.DefaultIfEmpty()
                      join p in db.PROCESSOS on plopco.CD_PROCESSO equals p.CD_PROCESSO into pLeft
                      from pOri in pLeft.DefaultIfEmpty()
                      join e in db.ENTIDADE on pOri.CD_CLIENTE equals e.CD_ENTIDADE into eLeft
                      from eOri in eLeft.DefaultIfEmpty()
                      join pr in db.PROCESSORESERVA on pOri.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                      from prOri in prLeft.DefaultIfEmpty()
                      join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                      from resOri in resLeft.DefaultIfEmpty()

                      join prc in db.PROCESSORESERVACONTAINER on prOri.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA into prcLeft
                      from prcOri in prcLeft.DefaultIfEmpty()
                      join c in db.CONTAINER on prcOri.CD_CONTAINER equals c.CD_CONTAINER into cLeft
                      from cOri in cLeft.DefaultIfEmpty()

                      join portolocal in db.LOCAIS on resOri.CD_PORTO_ORIGEM equals portolocal.CD_LOCAL into portolocalLeft
                      from portolocalOri in portolocalLeft.DefaultIfEmpty()

                      where lpco.NR_LPCO != null && lpco.NR_LPCO != "" && lpco.IC_SITUACAO != "DEFERIDO" && lpco.IC_SITUACAO != "CANCELADO" && lpco.IC_SITUACAO != "VENCIDO" && lpco.IC_SITUACAO != "ANULADO_REVOGADO"

                      select new camposLPCO
                      {
                          CD_DUE = (int?)due.CD_DUE,
                          CD_DUE_NF_LPCO = lpco.CD_DUE_NF_LPCO,
                          dt_registro = lpco.DT_REGISTRO_LPCO,
                          NR_PROCESSO = pOri.CD_NUMERO_PROCESSO != null ? "M-" + pOri.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + pOri.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                          NM_EXPORTADOR = eOri.NM_FANTASIA_ENTIDADE,
                          DS_REFERENCIA = pOri.DS_REFERENCIA_CLIENTE,
                          nr_lpco = lpco.NR_LPCO,
                          IC_STATUS_LPCO = lpco.IC_SITUACAO,
                          nr_container = cOri.CD_NUMERO_CONTAINER,
                          DT_DEADLINE_DRAFT = prOri.DT_DEAD_LINE_DRAFT,
                          DT_DEADLINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                          nr_csi = lpco.NR_CSI == null ? prcOri.NR_CSI : lpco.NR_CSI,
                          nr_lacre = lpco.NR_LACRE_SIF,
                          ds_unidade_vigiagro = unidv.DS_UNIDADE,
                          ds_situacao_especial = uso.DS_PROPOSTO,
                          NR_DUE = due.CD_NUMERO_DUE,
                          NR_RUC = due.CD_NUMERO_RUC,
                          IC_CONTINGENCIA = 0,
                          NM_PORTO_ORIGEM = portolocalOri.NM_CIDADE

                      });
            if (nrLpco != "")
            {
                dsLPCO = dsLPCO.Where(x => x.nr_lpco == nrLpco);
            }


            //dsLPCO = dsLPCO.Union(lstDUEProcesso);

            return dsLPCO.Distinct().ToList();
        }

        public List<camposLPCO> retornaDadosLPCO_Contigencia(string nrLpco)
        {
            //DateTime dtInicio = DateTime.Now.AddDays(1);

            IQueryable<camposLPCO> dsLPCO = Enumerable.Empty<camposLPCO>().AsQueryable();
            //IQueryable<camposLPCO> lstDUEProcesso = Enumerable.Empty<camposLPCO>().AsQueryable();

            dsLPCO = (from p in db.PROCESSOS
                      join e in db.ENTIDADE on p.CD_CLIENTE equals e.CD_ENTIDADE into eLeft
                      from eOri in eLeft.DefaultIfEmpty()
                      join pr in db.PROCESSORESERVA on p.CD_PROCESSO equals pr.CD_PROCESSO into prLeft
                      from prOri in prLeft.DefaultIfEmpty()
                      join res in db.RESERVAS on prOri.CD_RESERVA equals res.CD_RESERVA into resLeft
                      from resOri in resLeft.DefaultIfEmpty()
                      join prc in db.PROCESSORESERVACONTAINER on prOri.CD_PROCESSORESERVA equals prc.CD_PROCESSORESERVA into prcLeft
                      from prcOri in prcLeft.DefaultIfEmpty()
                      join c in db.CONTAINER on prcOri.CD_CONTAINER equals c.CD_CONTAINER into cLeft
                      from cOri in cLeft.DefaultIfEmpty()

                      join portolocal in db.LOCAIS on resOri.CD_PORTO_ORIGEM equals portolocal.CD_LOCAL into portolocalLeft
                      from portolocalOri in portolocalLeft.DefaultIfEmpty()

                      where prcOri.NR_LPCO != null && prcOri.NR_LPCO != "" && prcOri.IC_SITUACAO_LPCO != "DEFERIDO" && prcOri.IC_SITUACAO_LPCO != "CANCELADO" && prcOri.IC_SITUACAO_LPCO != "VENCIDO" && prcOri.IC_SITUACAO_LPCO != "ANULADO_REVOGADO"

                      select new camposLPCO
                      {

                          dt_registro = prcOri.DT_REGISTRO_LPCO,
                          NR_PROCESSO = p.CD_NUMERO_PROCESSO != null ? "M-" + p.CD_NUMERO_PROCESSO.Substring(4, 4) + "/" + p.CD_NUMERO_PROCESSO.Substring(0, 2) : "",
                          NM_EXPORTADOR = eOri.NM_FANTASIA_ENTIDADE,
                          DS_REFERENCIA = p.DS_REFERENCIA_CLIENTE,
                          nr_lpco = prcOri.NR_LPCO,
                          IC_STATUS_LPCO = prcOri.IC_SITUACAO_LPCO,
                          nr_container = FN_RETORNA_CONTAINER_PROCESSO(p.CD_PROCESSO),


                          DT_DEADLINE_DRAFT = prOri.DT_DEAD_LINE_DRAFT,
                          DT_DEADLINE_CARGA = prOri.DT_DEAD_LINE_CONTAINER,
                          nr_csi = prcOri.NR_CSI == null ? prcOri.NR_CSI : prcOri.NR_CSI,

                          nr_lacre = cOri.DS_LACRE_SIF,
                          //ds_unidade_vigiagro = unidv.DS_UNIDADE,
                          //ds_situacao_especial = uso.DS_PROPOSTO,
                          NR_DUE = p.NR_DUE,
                          NR_RUC = p.NR_RUC,
                          IC_CONTINGENCIA = 1,
                          NM_PORTO_ORIGEM = portolocalOri.NM_CIDADE

                      });
            if (nrLpco != "")
            {
                dsLPCO = dsLPCO.Where(x => x.nr_lpco == nrLpco);
            }


            //dsLPCO = dsLPCO.Union(lstDUEProcesso);

            return dsLPCO.Distinct().ToList();
        }

        public void AlimentarRetornoLPCO(int idLPCO, IRestResponse<PortalUnicoSiscomex.RetornoConsultaLPCO> consultaPortal)
        {

            if (consultaPortal != null)
            {

                string idSituacao = consultaPortal.Data.situacao.id;
                DateTime dtSituacao = DateTime.Now;
                if (consultaPortal.Data.dataSituacaoAtual != "")
                {
                    dtSituacao = Convert.ToDateTime(consultaPortal.Data.dataSituacaoAtual);
                }
                string dsSituacao = "";

                LPCO_SITUACAO lpco_sit = db.LPCO_SITUACAO.FirstOrDefault(p => p.CD_SITUACAO == idSituacao);
                if (lpco_sit != null)
                {
                    dsSituacao = lpco_sit.DS_SITUACAO;
                }
                LPCO_SITUACAO_HISTORICO lpco_hist = db.LPCO_SITUACAO_HISTORICO.FirstOrDefault(x => x.CD_NF_LPCO == idLPCO && x.CD_SITUACAO == consultaPortal.Data.situacao.id);
                if (lpco_hist != null)
                {
                    lpco_hist.DT_SITUACAO = dtSituacao;
                    lpco_hist.DT_CONSULTA = DateTime.Now;
                    db.SaveChanges();
                }
                else
                {
                    LPCO_SITUACAO_HISTORICO lpco_insert = new LPCO_SITUACAO_HISTORICO();
                    lpco_insert.CD_NF_LPCO = idLPCO;
                    lpco_insert.CD_SITUACAO = idSituacao;
                    lpco_insert.DS_SITUACAO = dsSituacao;
                    lpco_insert.DT_SITUACAO = dtSituacao;
                    lpco_insert.DT_CONSULTA = dtSituacao;
                    db.LPCO_SITUACAO_HISTORICO.Add(lpco_insert);
                    db.SaveChanges();
                }
            }
        }
        public void AtualizaLPCOInvalida(int idLPCO)
        {
            PROCESSORESERVACONTAINER lpco = db.PROCESSORESERVACONTAINER.FirstOrDefault(x => x.CD_PROCESSORESERVACONTAINER == idLPCO);

            //Força atualizar status dos processos
            //atualizaStatusProcesso(due.CD_DUE, 1);
            if (lpco != null)
            {
                lpco.IC_SITUACAO_LPCO = "CANCELADO";
                lpco.DT_CANCELADO = DateTime.Now;
                db.SaveChanges();

            }
        }
        public void AtualizaLPCOInvalidaNovo(int idLPCO, string nrLPCO)
        {
            PROCESSORESERVACONTAINER_LPCO lpco = db.PROCESSORESERVACONTAINER_LPCO.FirstOrDefault(x => x.CD_PROCESSORESERVACONTAINER == idLPCO && x.NR_LPCO == nrLPCO);
            //Força atualizar status dos processos
            //atualizaStatusProcesso(due.CD_DUE, 1);
            if (lpco != null)
            {
                lpco.IC_SITUACAO_LPCO = "CANCELADO";
                lpco.DT_CANCELADO = DateTime.Now;
                db.SaveChanges();

            }
        }

        public string AlimentarRetornoAcompanhamentoLPCO(int idLPCO, string nrLPCO, int icContigente, IRestResponse<PortalUnicoSiscomex.RetornoConsultaLPCO> consultaPortal)
        {
            #region Coleta os dados de retorno
            if (consultaPortal != null)
            {
                string idSituacao = consultaPortal.Data.situacao.id;
                string nrLpco = consultaPortal.Data.numero;
                //DateTime dtSituacao = DateTime.Now;
                DateTime dtSituacao = DateTime.Now;
                if (consultaPortal.Data.dataSituacaoAtual != "")
                {
                    dtSituacao = Convert.ToDateTime(consultaPortal.Data.dataSituacaoAtual);
                }
                string dsSituacao = "";
                DateTime dtConsulta = DateTime.Now;
                Email email = new Email();
                List<string> anexo = new List<string>();
                bool bDeferido = false;
                LPCO_SITUACAO lpco_sit = db.LPCO_SITUACAO.FirstOrDefault(p => p.CD_SITUACAO == idSituacao);
                if (lpco_sit != null)
                {
                    dsSituacao = lpco_sit.DS_SITUACAO;
                }
            #endregion
                //Recupera dados da DUE

                if (icContigente == 0)
                {
                    #region Atualiza na tabela de NF_LPCO
                    DUE_NF_LPCO lpco = db.DUE_NF_LPCO.FirstOrDefault(x => x.CD_DUE_NF_LPCO == idLPCO);

                    //Força atualizar status dos processos
                    //atualizaStatusProcesso(due.CD_DUE, 1);
                    if (lpco != null)
                    {
                        lpco.IC_SITUACAO = idSituacao;
                        //Se DUE registrada e a mesma não foi 
                        DateTime dtTransmissao = (DateTime)lpco.DT_REGISTRO_LPCO;
                        dtTransmissao = dtTransmissao.AddMinutes(20);

                        if (idSituacao == "DEFERIDO" && lpco.DT_SITUACAO_DEFERIDO == null)
                        {

                            lpco.DT_SITUACAO_DEFERIDO = DateTime.Now;
                            bDeferido = true;
                        }

                        if (idSituacao == "INDEFERIDO" && lpco.DT_SITUACAO_INDEFERIDO == null)
                        {
                            lpco.DT_SITUACAO_INDEFERIDO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA INDEFERIDO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "");
                        }

                        if (idSituacao == "EM_EXIGENCIA" && lpco.DT_EM_EXIGENCIA == null)
                        {
                            lpco.DT_EM_EXIGENCIA = DateTime.Now;

                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM EXIGÊNCIA: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "");

                        }

                        if (idSituacao == "CANCELADO" && lpco.DT_CANCELADO == null)
                        {
                            lpco.DT_CANCELADO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA CANCELADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "");
                        }
                        if (idSituacao == "ESGOTADO" && lpco.DT_ESGOTADO == null)
                        {
                            lpco.DT_ESGOTADO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA ESGOTADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "");
                        }

                        if (idSituacao == "RESPOSTA_EXIGENCIA" && lpco.DT_RESPOSTA_EXIGENCIA == null)
                        {
                            lpco.DT_RESPOSTA_EXIGENCIA = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM EXIGÊNCIA: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "");
                        }

                        if (idSituacao == "ANULADO_REVOGADO" && lpco.DT_ANULADO_REVOGADO == null)
                        {
                            lpco.DT_ANULADO_REVOGADO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA ANULADO REVOGADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "");
                        }
                        if (idSituacao == "EM_VERIFIVCACAO" && lpco.DT_EM_VERIFICACAO == null)
                        {
                            lpco.DT_EM_VERIFICACAO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM VERIFICAÇÃO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "");
                        }
                        if (idSituacao == "EM_INSPECAO" && lpco.DT_EM_INSPECAO == null)
                        {
                            lpco.DT_EM_INSPECAO = DateTime.Now;
                        }
                        if (idSituacao == "VENCIDO" && lpco.DT_VENCIDO == null)
                        {
                            lpco.DT_VENCIDO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA VENCIDO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "");
                        }


                        if (idSituacao == "PARA_ALTERACAO" && lpco.DT_ALTERACAO == null)
                        {
                            lpco.DT_ALTERACAO = DateTime.Now;
                        }

                        db.SaveChanges();
                        if (bDeferido)
                        {
                            //Atualiza o status do TF
                            DUE_NF due = db.DUE_NF.FirstOrDefault(x => x.CD_DUE_NF_LPCO == idLPCO);
                            if (due != null)
                            {
                                if (due.CD_DUE != null)
                                {
                                    atualizaStatusProcesso((int)due.CD_DUE, 1);
                                    insereFollowUpDUE((int)due.CD_DUE, 1, DateTime.Now, "L");
                                }
                            }
                        }
                    }
                    #endregion Atualiza na tabela de NF_LPCO
                }
                else
                {

                    int? qtdReservaContainer = (from prcLCO in db.PROCESSORESERVACONTAINER_LPCO
                                                where prcLCO.CD_PROCESSORESERVACONTAINER == idLPCO && prcLCO.NR_LPCO == nrLPCO
                                                select prcLCO.CD_PROCESSORESERVACONTAINER_LPCO).Count();

                    if (qtdReservaContainer == 0)
                    {

                        string icViaTransAux = (from prc in db.PROCESSORESERVACONTAINER
                                                join pr in db.PROCESSORESERVA on prc.CD_PROCESSORESERVA equals pr.CD_PROCESSORESERVA
                                                join p in db.PROCESSOS on pr.CD_PROCESSO equals p.CD_PROCESSO
                                                join v in db.VIATRANS on p.STR_CODIGOVIATRANSPORTE equals v.STR_CODIGOVIATRANSPORTE
                                                where prc.CD_PROCESSORESERVACONTAINER == idLPCO
                                                select v.IC_TIPO_TRANSPORTE).FirstOrDefault();

                        PROCESSORESERVACONTAINER_LPCO itemInsertLPCO = new PROCESSORESERVACONTAINER_LPCO();
                        itemInsertLPCO.CD_PROCESSORESERVACONTAINER = idLPCO;
                        itemInsertLPCO.IC_TIPO_VIATRANS = icViaTransAux;
                        itemInsertLPCO.NR_LPCO = nrLPCO;
                        itemInsertLPCO.DT_REGISTRO_LPCO = DateTime.Now;
                        itemInsertLPCO.IC_SITUACAO_LPCO = "AGUARDANDO";
                        db.PROCESSORESERVACONTAINER_LPCO.Add(itemInsertLPCO);
                        db.SaveChanges();
                    }


                    // PROCESSORESERVACONTAINER lpco = db.PROCESSORESERVACONTAINER.FirstOrDefault(x => x.CD_PROCESSORESERVACONTAINER == idLPCO);
                    PROCESSORESERVACONTAINER_LPCO lpco = db.PROCESSORESERVACONTAINER_LPCO.FirstOrDefault(x => x.CD_PROCESSORESERVACONTAINER == idLPCO && x.NR_LPCO == nrLPCO);

                    //Força atualizar status dos processos
                    //atualizaStatusProcesso(due.CD_DUE, 1);
                    if (lpco != null)
                    {
                        lpco.IC_SITUACAO_LPCO = idSituacao;
                        //Se DUE registrada e a mesma não foi 
                        DateTime dtTransmissao = (DateTime)lpco.DT_REGISTRO_LPCO;
                        dtTransmissao = dtTransmissao.AddMinutes(20);

                        if (idSituacao == "DEFERIDO" && lpco.DT_SITUACAO_DEFERIDO == null)
                        {

                            lpco.DT_SITUACAO_DEFERIDO = DateTime.Now;
                            //bDeferido = true;
                        }

                        if (idSituacao == "INDEFERIDO" && lpco.DT_SITUACAO_INDEFERIDO == null)
                        {
                            lpco.DT_SITUACAO_INDEFERIDO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA INDEFERIDO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "", icContigente);
                        }

                        if (idSituacao == "EM_EXIGENCIA" && lpco.DT_EM_EXIGENCIA == null)
                        {
                            lpco.DT_EM_EXIGENCIA = DateTime.Now;

                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM EXIGÊNCIA: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "", icContigente);
                        }

                        if (idSituacao == "CANCELADO" && lpco.DT_CANCELADO == null)
                        {
                            lpco.DT_CANCELADO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA CANCELADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "", icContigente);
                        }
                        if (idSituacao == "ESGOTADO" && lpco.DT_ESGOTADO == null)
                        {
                            lpco.DT_ESGOTADO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA ESGOTADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "", icContigente);
                        }

                        if (idSituacao == "RESPOSTA_EXIGENCIA" && lpco.DT_RESPOSTA_EXIGENCIA == null)
                        {
                            lpco.DT_RESPOSTA_EXIGENCIA = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM EXIGÊNCIA: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "", icContigente);
                        }

                        if (idSituacao == "ANULADO_REVOGADO" && lpco.DT_ANULADO_REVOGADO == null)
                        {
                            lpco.DT_ANULADO_REVOGADO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA ANULADO REVOGADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "", icContigente);
                        }
                        if (idSituacao == "EM_VERIFIVCACAO" && lpco.DT_EM_VERIFICACAO == null)
                        {
                            lpco.DT_EM_VERIFICACAO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM VERIFICAÇÃO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "", icContigente);
                        }
                        if (idSituacao == "EM_INSPECAO" && lpco.DT_EM_INSPECAO == null)
                        {
                            lpco.DT_EM_INSPECAO = DateTime.Now;
                        }
                        if (idSituacao == "VENCIDO" && lpco.DT_VENCIDO == null)
                        {
                            lpco.DT_VENCIDO = DateTime.Now;
                            email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA VENCIDO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, "", icContigente);
                        }


                        if (idSituacao == "PARA_ALTERACAO" && lpco.DT_ALTERACAO == null)
                        {
                            lpco.DT_ALTERACAO = DateTime.Now;
                        }

                        db.SaveChanges();

                        List<listaProcessoContainerLPCO> listaProcessoContainerLPCO = new List<listaProcessoContainerLPCO>();
                        listaProcessoContainerLPCO = (from prcLPCO in db.PROCESSORESERVACONTAINER_LPCO
                                                      join prc in db.PROCESSORESERVACONTAINER on prcLPCO.CD_PROCESSORESERVACONTAINER equals prc.CD_PROCESSORESERVACONTAINER
                                                      where prcLPCO.CD_PROCESSORESERVACONTAINER == idLPCO && prcLPCO.DT_SITUACAO_DEFERIDO == null
                                                      select new listaProcessoContainerLPCO
                                                      {
                                                          CD_PROCESSORESERVACONTAINER = prcLPCO.CD_PROCESSORESERVACONTAINER,
                                                          CD_PROCESSORESERVA = prc.CD_PROCESSORESERVA
                                                      }).Distinct().ToList();

                        //if (bDeferido)
                        if (listaProcessoContainerLPCO.Count == 0)
                        {
                            int? cdProcessoReserva = (from prcLPCO in db.PROCESSORESERVACONTAINER_LPCO
                                                      join prc in db.PROCESSORESERVACONTAINER on prcLPCO.CD_PROCESSORESERVACONTAINER equals prc.CD_PROCESSORESERVACONTAINER
                                                      where prcLPCO.CD_PROCESSORESERVACONTAINER == idLPCO
                                                      select prc.CD_PROCESSORESERVA).FirstOrDefault();

                            if (cdProcessoReserva != null)
                            {
                                //Atualiza o status do TF
                                //PROCESSORESERVA pr = db.PROCESSORESERVA.FirstOrDefault(x => x.CD_PROCESSORESERVA == lpco.CD_PROCESSORESERVA);
                                PROCESSORESERVA pr = db.PROCESSORESERVA.FirstOrDefault(x => x.CD_PROCESSORESERVA == cdProcessoReserva);

                                if (pr != null)
                                {
                                    PROCESSOS processo = db.PROCESSOS.FirstOrDefault(x => x.CD_PROCESSO == pr.CD_PROCESSO);

                                    if (processo != null)
                                    {

                                        atualizaStatusProcesso2((int)processo.CD_PROCESSO, 1);
                                        EVENTO evento = db.EVENTO.FirstOrDefault(x => x.DS_EVENTO == "LPCO/MAPA DEFERIDO");
                                        if (evento != null)
                                            InsereFollowUpProcesso((int)processo.CD_PROCESSO, evento.CD_EVENTO, 1, DateTime.Now);
                                    }
                                }
                            }
                        }
                    }

                }
                return idSituacao;
            }
            else
            {
                return null;
            }
        }


        public string AlimentarRetornoAcompanhamentoLPCO(int idLog, retornoLPCO conteudo, string dsRecebido)
        {

            if (conteudo != null)
            {
                #region Coleta os dados de retorno
                string idSituacao = conteudo.novaSituacao.id;
                string nrLpco = conteudo.numeroLPCO;
                string dsJustificativa = conteudo.justificativa;
                string dsSituacao = conteudo.novaSituacao.descricao;
                int idLPCO = 0;
                int icContigente = 0;
                //DateTime dtSituacao = DateTime.Now;
                #endregion

                DUE_NF_LPCO lpco = db.DUE_NF_LPCO.FirstOrDefault(x => x.NR_LPCO == nrLpco && x.DT_CANCELADO == null);


                //PROCESSORESERVACONTAINER process = null;
                //PROCESSORESERVACONTAINER_LPCO process = null;
                if (lpco == null)
                {
                    /*
                    int? qtdReservaContainer = (from prcLCO in db.PROCESSORESERVACONTAINER_LPCO
                                                where prcLCO.NR_LPCO == nrLpco
                                                select prcLCO.CD_PROCESSORESERVACONTAINER_LPCO).Count();

                    if (qtdReservaContainer == 0)
                    {

                        int? cdProcessoContainer = (from prc in db.PROCESSORESERVACONTAINER
                                                    where prc.NR_LPCO == nrLpco
                                                    select prc.CD_PROCESSORESERVACONTAINER).FirstOrDefault();

                        if (cdProcessoContainer != null)
                        {
                            string icViaTransAux = (from prc in db.PROCESSORESERVACONTAINER
                                                    join pr in db.PROCESSORESERVA on prc.CD_PROCESSORESERVA equals pr.CD_PROCESSORESERVA
                                                    join p in db.PROCESSOS on pr.CD_PROCESSO equals p.CD_PROCESSO
                                                    join v in db.VIATRANS on p.STR_CODIGOVIATRANSPORTE equals v.STR_CODIGOVIATRANSPORTE
                                                    where prc.CD_PROCESSORESERVACONTAINER == cdProcessoContainer
                                                    select v.IC_TIPO_TRANSPORTE).FirstOrDefault();

                            PROCESSORESERVACONTAINER_LPCO itemInsertLPCO = new PROCESSORESERVACONTAINER_LPCO();
                            itemInsertLPCO.CD_PROCESSORESERVACONTAINER = (int)cdProcessoContainer;
                            itemInsertLPCO.IC_TIPO_VIATRANS = icViaTransAux;
                            itemInsertLPCO.NR_LPCO = nrLpco;
                            itemInsertLPCO.DT_REGISTRO_LPCO = DateTime.Now;
                            itemInsertLPCO.IC_SITUACAO_LPCO = "AGUARDANDO";
                            db.PROCESSORESERVACONTAINER_LPCO.Add(itemInsertLPCO);
                            db.SaveChanges();
                        }
                    }


                    //process = db.PROCESSORESERVACONTAINER.FirstOrDefault(x => x.NR_LPCO == nrLpco);
                    process = db.PROCESSORESERVACONTAINER_LPCO.FirstOrDefault(x => x.NR_LPCO == nrLpco);
                    if (process != null)
                    {
                        idLPCO = process.CD_PROCESSORESERVACONTAINER;
                        icContigente = 1;
                    }
                    */
                }
                else
                {
                    idLPCO = lpco.CD_DUE_NF_LPCO;
                }

                if (idLPCO != 0)
                {



                    string dia, mes, ano, hora, min, sec, mil;
                    string dataFormatada = "";
                    dia = conteudo.dataEvento.Substring(0, 2);
                    mes = conteudo.dataEvento.Substring(3, 2);
                    ano = conteudo.dataEvento.Substring(6, 4);
                    hora = conteudo.dataEvento.Substring(11, 2);
                    min = conteudo.dataEvento.Substring(14, 2);
                    sec = conteudo.dataEvento.Substring(17, 2);
                    mil = conteudo.dataEvento.Substring(20, 3);

                    //dataFormatada = ano + "/" + mes + "/" + dia + " " + hora + ":" + min + ":" + sec;
                    dataFormatada = ano + "/" + mes + "/" + dia + " " + hora + ":" + min + ":" + sec + "." + mil;


                    DateTime dtSituacao = Convert.ToDateTime(dataFormatada);





                    DateTime dtConsulta = DateTime.Now;
                    Email email = new Email();
                    List<string> anexo = new List<string>();
                    bool bDeferido = false;


                    //Recupera dados da DUE

                    if (icContigente == 0)
                    {


                        var verifica = (from h in db.LPCO_SITUACAO_HISTORICO
                                        where h.CD_NF_LPCO == idLPCO && h.NR_LPCO == nrLpco

                                        select new { DT_SITUACAO = h.DT_SITUACAO2 == null ? h.DT_SITUACAO : h.DT_SITUACAO2, DS_SITUACAO = h.DS_SITUACAO }).OrderByDescending(x => x.DT_SITUACAO).FirstOrDefault();

                        LOG_NOTICACAO_LPCO log1 = db.LOG_NOTICACAO_LPCO.FirstOrDefault(x => x.ID_LOG == idLog);
                        if (log1 != null)
                        {

                            LPCO_SITUACAO_HISTORICO lpco_insert = new LPCO_SITUACAO_HISTORICO();
                            lpco_insert.CD_NF_LPCO = idLPCO;
                            lpco_insert.CD_SITUACAO = idSituacao;
                            lpco_insert.DS_SITUACAO = dsSituacao.ToUpper();
                            lpco_insert.DT_SITUACAO = dtSituacao;
                            lpco_insert.DT_SITUACAO2 = dtSituacao;
                            lpco_insert.DT_CONSULTA = dtSituacao;
                            lpco_insert.SG_MODO = "D";
                            lpco_insert.DS_RECEBIDO = dsRecebido;
                            lpco_insert.DS_JUSTIFICATIVA = dsJustificativa;
                            lpco_insert.NR_LPCO = nrLpco;
                            db.LPCO_SITUACAO_HISTORICO.Add(lpco_insert);

                            log1.DT_ATUALIZADO = DateTime.Now;

                            db.SaveChanges();
                        }
                        // Se a data for menor que a ultima gravada então dispensa
                        if (verifica != null)
                        {
                            if ((verifica.DT_SITUACAO >= dtSituacao || verifica.DS_SITUACAO == "DEFERIDO") && (dsSituacao.ToUpper() != "VENCIDO" && dsSituacao.ToUpper() != "INDEFERIDO"))
                                return null;
                        }






                        if (lpco != null)
                        {
                            //Se a LPCO já foi deferida então não muda o status dela, mesmo que o portal envie outro
                            if (idSituacao != "DEFERIDO")
                                lpco.IC_SITUACAO = idSituacao;
                            //Se DUE registrada e a mesma não foi 
                            DateTime dtTransmissao = (DateTime)lpco.DT_REGISTRO_LPCO;
                            dtTransmissao = dtTransmissao.AddMinutes(20);

                            if (idSituacao == "DEFERIDO" && lpco.DT_SITUACAO_DEFERIDO == null)
                            {
                                lpco.IC_SITUACAO = idSituacao;
                                lpco.DT_SITUACAO_DEFERIDO = DateTime.Now;

                                //atualizaStatusProcesso2((int)lpco.CD_PROCESSO, 1);
                                atualizaAtividadesdoSistemaLPCO(lpco.CD_DUE_NF_LPCO, 1, "PEXLDEF", 0);
                                insereFollowUpLPCO((int)lpco.CD_DUE_NF_LPCO, 1, DateTime.Now, "D");


                            }

                            if (idSituacao == "INDEFERIDO" && lpco.DT_SITUACAO_INDEFERIDO == null)
                            {
                                lpco.DT_SITUACAO_INDEFERIDO = DateTime.Now;
                                
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA INDEFERIDO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                                atualizaAtividadesdoSistemaLPCO(lpco.CD_DUE_NF_LPCO, 1, "PEXLIND", 0);
                                insereFollowUpLPCO((int)lpco.CD_DUE_NF_LPCO, 1, DateTime.Now, "I");
                            }

                            if (idSituacao == "EM_EXIGENCIA" && lpco.DT_EM_EXIGENCIA == null)
                            {
                                lpco.DT_EM_EXIGENCIA = DateTime.Now;

                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM EXIGÊNCIA: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                                atualizaAtividadesdoSistemaLPCO(lpco.CD_DUE_NF_LPCO, 1, "PEXLEXI", 0);
                                insereFollowUpLPCO((int)lpco.CD_DUE_NF_LPCO, 1, DateTime.Now, "E");
                            }

                            if (idSituacao == "CANCELADO" && lpco.DT_CANCELADO == null)
                            {
                                lpco.DT_CANCELADO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA CANCELADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                                atualizaAtividadesdoSistemaLPCO(lpco.CD_DUE_NF_LPCO, 1, "PEXLCAN", 0);
                                insereFollowUpLPCO((int)lpco.CD_DUE_NF_LPCO, 1, DateTime.Now, "C");
                            }
                            if (idSituacao == "ESGOTADO" && lpco.DT_ESGOTADO == null)
                            {
                                lpco.DT_ESGOTADO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA ESGOTADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                            }

                            if (idSituacao == "RESPOSTA_EXIGENCIA" && lpco.DT_RESPOSTA_EXIGENCIA == null)
                            {
                                lpco.DT_RESPOSTA_EXIGENCIA = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM EXIGÊNCIA: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                                atualizaAtividadesdoSistemaLPCO(lpco.CD_DUE_NF_LPCO, 1, "PEXLREX", 0);
                                insereFollowUpLPCO((int)lpco.CD_DUE_NF_LPCO, 1, DateTime.Now, "E");
                            }

                            if (idSituacao == "ANULADO_REVOGADO" && lpco.DT_ANULADO_REVOGADO == null)
                            {
                                lpco.DT_ANULADO_REVOGADO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA ANULADO REVOGADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                            }
                            if (idSituacao == "EM_VERIFICACAO" && lpco.DT_EM_VERIFICACAO == null)
                            {
                                lpco.DT_EM_VERIFICACAO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM VERIFICAÇÃO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                                atualizaAtividadesdoSistemaLPCO(lpco.CD_DUE_NF_LPCO, 1, "PEXLVER", 0);
                                insereFollowUpLPCO((int)lpco.CD_DUE_NF_LPCO, 1, DateTime.Now, "F");
                            }
                            if (idSituacao == "EM_INSPECAO" && lpco.DT_EM_INSPECAO == null)
                            {
                                lpco.DT_EM_INSPECAO = DateTime.Now;
                                atualizaAtividadesdoSistemaLPCO(lpco.CD_DUE_NF_LPCO, 1, "PEXLINS", 0);
                                insereFollowUpLPCO((int)lpco.CD_DUE_NF_LPCO, 1, DateTime.Now, "N");
                            }
                            if (idSituacao == "VENCIDO" && lpco.DT_VENCIDO == null)
                            {
                                lpco.DT_VENCIDO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA VENCIDO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                                atualizaAtividadesdoSistemaLPCO(lpco.CD_DUE_NF_LPCO, 1, "PEXLVEN", 0);
                                insereFollowUpLPCO((int)lpco.CD_DUE_NF_LPCO, 1, DateTime.Now, "P");
                            }


                            if (idSituacao == "PARA_ALTERACAO" && lpco.DT_ALTERACAO == null)
                            {
                                lpco.DT_ALTERACAO = DateTime.Now;
                            }

                            db.SaveChanges();

                        }
                    }
                    else
                    {

                        //PROCESSORESERVACONTAINER lpco = db.PROCESSORESERVACONTAINER.FirstOrDefault(x => x.CD_PROCESSORESERVACONTAINER == idLPCO);

                        //Força atualizar status dos processos
                        //atualizaStatusProcesso(due.CD_DUE, 1);
                        /*
                        if (process != null)
                        {
                            process.IC_SITUACAO_LPCO = idSituacao;
                            //Se DUE registrada e a mesma não foi 
                            DateTime dtTransmissao = (DateTime)process.DT_REGISTRO_LPCO;
                            dtTransmissao = dtTransmissao.AddMinutes(20);

                            if (idSituacao == "DEFERIDO" && process.DT_SITUACAO_DEFERIDO == null)
                            {

                                process.DT_SITUACAO_DEFERIDO = DateTime.Now;
                                bDeferido = true;
                            }

                            if (idSituacao == "INDEFERIDO" && process.DT_SITUACAO_INDEFERIDO == null)
                            {
                                process.DT_SITUACAO_INDEFERIDO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA INDEFERIDO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                            }

                            if (idSituacao == "EM_EXIGENCIA" && process.DT_EM_EXIGENCIA == null)
                            {
                                process.DT_EM_EXIGENCIA = DateTime.Now;

                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM EXIGÊNCIA: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                            }

                            if (idSituacao == "CANCELADO" && process.DT_CANCELADO == null)
                            {
                                process.DT_CANCELADO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA CANCELADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                            }
                            if (idSituacao == "ESGOTADO" && process.DT_ESGOTADO == null)
                            {
                                process.DT_ESGOTADO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA ESGOTADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                            }

                            if (idSituacao == "RESPOSTA_EXIGENCIA" && process.DT_RESPOSTA_EXIGENCIA == null)
                            {
                                process.DT_RESPOSTA_EXIGENCIA = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM EXIGÊNCIA: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                            }

                            if (idSituacao == "ANULADO_REVOGADO" && process.DT_ANULADO_REVOGADO == null)
                            {
                                process.DT_ANULADO_REVOGADO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA ANULADO REVOGADO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                            }
                            if (idSituacao == "EM_VERIFIVCACAO" && process.DT_EM_VERIFICACAO == null)
                            {
                                process.DT_EM_VERIFICACAO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA EM VERIFICAÇÃO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                            }
                            if (idSituacao == "EM_INSPECAO" && process.DT_EM_INSPECAO == null)
                            {
                                process.DT_EM_INSPECAO = DateTime.Now;
                            }
                            if (idSituacao == "VENCIDO" && process.DT_VENCIDO == null)
                            {
                                process.DT_VENCIDO = DateTime.Now;
                                email.EnviaEmailLPCO(strEmailLPCO, "LPCO/MAPA VENCIDO: " + idSituacao.ToString(), dtSituacao, nrLpco, anexo, dsJustificativa);
                            }


                            if (idSituacao == "PARA_ALTERACAO" && process.DT_ALTERACAO == null)
                            {
                                process.DT_ALTERACAO = DateTime.Now;
                            }

                            db.SaveChanges();
                            LOG_NOTICACAO_LPCO log1 = db.LOG_NOTICACAO_LPCO.FirstOrDefault(x => x.ID_LOG == idLog);
                            if (log1 != null)
                            {
                                log1.DT_ATUALIZADO = DateTime.Now;
                                db.SaveChanges();
                            }
                            if (bDeferido)
                            {
                                int? cdProcessoReserva = (from prc in db.PROCESSORESERVACONTAINER
                                                          where prc.CD_PROCESSORESERVACONTAINER == process.CD_PROCESSORESERVACONTAINER
                                                          select prc.CD_PROCESSORESERVA).FirstOrDefault();


                                //Atualiza o status do TF
                                PROCESSORESERVA pr = db.PROCESSORESERVA.FirstOrDefault(x => x.CD_PROCESSORESERVA == cdProcessoReserva);

                                if (pr != null)
                                {
                                    PROCESSOS processo = db.PROCESSOS.FirstOrDefault(x => x.CD_PROCESSO == pr.CD_PROCESSO);

                                    if (processo != null)
                                    {

                                        atualizaStatusProcesso2((int)processo.CD_PROCESSO, 1);
                                        EVENTO evento = db.EVENTO.FirstOrDefault(x => x.DS_EVENTO == "LPCO/MAPA DEFERIDO");
                                        if (evento != null)
                                            InsereFollowUpProcesso((int)processo.CD_PROCESSO, evento.CD_EVENTO, 1, DateTime.Now);
                                    }
                                }
                            }
                        }
                        */
                    }
                    return idSituacao;
                }
                else
                {
                    LOG_NOTICACAO_LPCO log1 = db.LOG_NOTICACAO_LPCO.FirstOrDefault(x => x.ID_LOG == idLog);
                    if (log1 != null)
                    {
                        db.LOG_NOTICACAO_LPCO.Remove(log1);
                        db.SaveChanges();
                    }
                    return null;
                }
            }
            return null;

        }
    }
}
