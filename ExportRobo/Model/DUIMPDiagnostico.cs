using ExportRobo.DataBase;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExportRobo.Model
{
    class DUIMPDiagnostico
    {
        Model1Container db = new Model1Container();

        public class camposDiagnosticoPesquisa
        {
            public int? ID_LOG { get; set; }
            public string DS_INCOMING { get; set; }
            public string NR_DUIMP { get; set; }
        }

        public class retornoDiagnostico
        {
            public DateTime dataEvento { get; set; }
            public string code { get; set; }
            public string message { get; set; }
            public _identificacao identificacao { get; set; }
            public string situacaoDuimp { get; set; }
            public string evento { get; set; }
            public _diagnostico diagnostico { get; set; }
            public string niImportador { get; set; }
        }

        public class _identificacao
        {
            public string numero { get; set; }
            public string versao { get; set; }
        }

        public class _diagnostico {

           public string situacao { get; set; }
          
            public DateTime? dataGeracao { get; set; }

            public List<_resultado> resultado { get; set; }
        }

        public class _resultado
        {
           
            public string tipo { get; set; }
            public string item { get; set; }

            public _mensagem mensagem { get; set; }

            public string situacaoDuimp { get; set; }
            public string sistemaOrigem { get; set; }
            
        }

        public class _mensagem {

            public string codigo { get; set; }
            public string texto { get; set; }
        }

        public class _situacaoDuimp
        {
            public string evento { get; set; }
            public DateTime? dataEvento { get; set; }
        }
       

        public List<camposDiagnosticoPesquisa> retornaConsultaDiagnosticoDUImpWebHooks()
        {

            var lstWeb = (from hist in db.LOG_NOTICACAO_DIAGNOSTICO_DUIMP
                          where hist.DT_ATUALIZADO == null
                          orderby hist.DT_LOG
                          select new camposDiagnosticoPesquisa
                          {
                              ID_LOG = hist.ID_LOG,
                              DS_INCOMING = hist.DS_MENSAGEM,
                              NR_DUIMP = hist.NR_DUIMP
                          }).ToList();

            return lstWeb;

        }

        public Boolean? AlimentarRetornoDUIMPDiagnostico(int? idLog, string log)
        {
            try
            {
                retornoDiagnostico retorno = new retornoDiagnostico();
                retorno = SimpleJson.DeserializeObject<retornoDiagnostico>(log);

                string nrDUIMP = retorno.identificacao.numero;
                string nrVersao = retorno.identificacao.versao;

                string nmSituacao = retorno.diagnostico.situacao;
                DateTime? dtGeracao = retorno.diagnostico.dataGeracao;
                


                List<_resultado> listaResultado = retorno.diagnostico.resultado;

                
                int? cdDiagnostico = (from diag in db.DUIMP_DIAGNOSTICO
                                      join dicp in db.dicapa on diag.CD_DICAPA equals dicp.CD_DICAPA
                                      where dicp.NR_REGISTRO_DUIMP == nrDUIMP && diag.DS_VERSAO == nrVersao
                                      orderby diag.CD_DIAGNOSTICO descending
                                      select diag.CD_DIAGNOSTICO).FirstOrDefault();


                int? cdDICapa = (from diag in db.DUIMP_DIAGNOSTICO
                                      join dicp in db.dicapa on diag.CD_DICAPA equals dicp.CD_DICAPA
                                      where dicp.NR_REGISTRO_DUIMP == nrDUIMP && diag.DS_VERSAO == nrVersao
                                      orderby diag.CD_DIAGNOSTICO descending
                                      select diag.CD_DICAPA).FirstOrDefault();


                if (cdDiagnostico != null && cdDiagnostico != 0)
                {
                    string cdSituacao = retorno.code;
                    string dsSituacao = retorno.diagnostico.situacao;
                    DateTime? dtSituacao = retorno.diagnostico.dataGeracao;
                    DateTime? dtConsulta = retorno.dataEvento;
                    string nrDUImp = retorno.identificacao.numero;

                    DUIMP_DIAGNOSTICO_SITUACAO_HISTORICO diagnostico_hist = db.DUIMP_DIAGNOSTICO_SITUACAO_HISTORICO.FirstOrDefault(x => x.CD_DIAGNOSTICO == cdDiagnostico && x.CD_SITUACAO == cdSituacao);
                    if (diagnostico_hist != null)
                    {
                        diagnostico_hist.DT_SITUACAO = dtSituacao;
                        diagnostico_hist.DT_CONSULTA = DateTime.Now;
                        db.SaveChanges();
                    }
                    else
                    {
                        DUIMP_DIAGNOSTICO_SITUACAO_HISTORICO diagnosticoinsert = new DUIMP_DIAGNOSTICO_SITUACAO_HISTORICO();
                        diagnosticoinsert.CD_DIAGNOSTICO = cdDiagnostico;
                        diagnosticoinsert.CD_DICAPA = cdDICapa;
                        diagnosticoinsert.CD_SITUACAO = cdSituacao;
                        diagnosticoinsert.DT_SITUACAO2 = dtSituacao;

                        diagnosticoinsert.DS_SITUACAO = dsSituacao;
                        diagnosticoinsert.DT_SITUACAO = dtSituacao;
                        diagnosticoinsert.DT_CONSULTA = dtConsulta;
                        diagnosticoinsert.DS_RECEBIDO = log;
                        diagnosticoinsert.NR_DUIMP = nrDUImp;
                        db.DUIMP_DIAGNOSTICO_SITUACAO_HISTORICO.Add(diagnosticoinsert);
                        db.SaveChanges();
                    }

                    foreach (var item in listaResultado)
                    {

                        DUIMP_DIAGNOSTICO_ITEM diagnosticoItem = new DUIMP_DIAGNOSTICO_ITEM();
                        diagnosticoItem.CD_DIAGNOSTICO = cdDiagnostico;
                        diagnosticoItem.NM_SITUACAO = nmSituacao;
                        diagnosticoItem.NM_TIPO_ITEM = item.tipo;
                        diagnosticoItem.NM_ITEM = item.mensagem.texto;
                        diagnosticoItem.CODIGO_ITEM = item.mensagem.codigo;
                        diagnosticoItem.IC_ORIGEM_ERRO_ALERTA = item.sistemaOrigem;
                        diagnosticoItem.DT_GERACAO = dtGeracao;
                        diagnosticoItem.DT_CADASTRO = DateTime.Now;
                        db.DUIMP_DIAGNOSTICO_ITEM.Add(diagnosticoItem);
                        db.SaveChanges();
                    }
                }



                LOG_NOTICACAO_DIAGNOSTICO_DUIMP _logNotificacaoDiag = db.LOG_NOTICACAO_DIAGNOSTICO_DUIMP.SingleOrDefault(x => x.ID_LOG == idLog);
                _logNotificacaoDiag.DT_ATUALIZADO = DateTime.Now;
                db.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
