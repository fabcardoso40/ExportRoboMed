using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestSharp;
using System.Text.RegularExpressions;
using ExportRobo.DataBase;

namespace ExportRobo.Model
{
    class ConsultarPortal : PortalUnicoSiscomex
    {
        Model1Container db = new Model1Container();
        public bool RealizarConsulta(string DUE, int idDUE, int icContigente, IRestResponse<ExportRobo.Model.PortalUnicoSiscomex.RetornoAutenticacao> Autentica)
        {
            string erroAutentica = "";
            try
            {
                
                PortalUnicoSiscomex portal = new PortalUnicoSiscomex();
                
                IRestResponse<PortalUnicoSiscomex.RetornoConsulta> consultaPortal = portal.Consultar(DUE,0/*, Autenticacao*/);
                if (consultaPortal == null)
                {
                    return false;
                }
                erroAutentica = consultaPortal.ErrorMessage;

                DUE due = new Model.DUE();
                if (consultaPortal.ErrorException != null || consultaPortal.StatusCode.ToString() != "OK")
                {
                    //Se vier o status sem conteudo então baixa a DUE e não procura mais
                    if (consultaPortal.StatusCode == System.Net.HttpStatusCode.NoContent) {
                        due.BaixaDUEProcessoNaoExiste(idDUE);
                        
                    }
                    if (consultaPortal.Content.Contains("Foi atingido o limite de acessos permitidos"))
                    {
                        Match match;
                        match = Regex.Match(consultaPortal.Content, @"A funcionalidade estará disponível novamente às [0-9]{2}:[0-9]{2}", RegexOptions.IgnoreCase);
                        string resultado = match.Value;

                        if (resultado != "")
                        {
                            //Atualiza o horário da proxima consulta
                            resultado = resultado.Replace("A funcionalidade estará disponível novamente às ", "");
                            PARAMETRO parametro = db.PARAMETRO.FirstOrDefault(p => p.NM_PARAMETRO == "HR CONSULTA DUE");
                            DateTime dtHora = DateTime.Now.Date;

                            string sData = dtHora.ToString().Substring(0, 10) + " " + resultado;
                            parametro.VR_PARAMETRO = sData;
                            db.SaveChanges();
                            
                        }
                    }
                    string Log = "Data do processamento: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "\r\n";
                    Log += "DUE: " + DUE + "\r\n";
                    Log += "Status Code: " + consultaPortal.StatusCode.ToString() + "\r\n";
                    Log += "Response Status: " + consultaPortal.ResponseStatus.ToString() + "\r\n";
                    //Log += consultaPortal.ErrorException.Message + "\r\n";
                    if (consultaPortal.ErrorException != null)
                    {
                        Log += consultaPortal.ErrorException.InnerException.Message + "\r\n";
                    }
                    Log += consultaPortal.Content + "\r\n";
                    string conteudoArquivoTexto = String.Empty;
                    string caminho = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\LogPortalUnicoSiscomex\\" + Environment.MachineName + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                    Directory.CreateDirectory(Path.GetDirectoryName(caminho));
                    if (File.Exists(caminho))
                    {
                        conteudoArquivoTexto = File.ReadAllText(caminho);
                    }
                    string ConteudoArquivoLog = Log + "\r\n \r\n \r\n" + conteudoArquivoTexto;
                    File.WriteAllText(caminho, ConteudoArquivoLog);
                    return false;
                }
                else
                {
                    /*
                    foreach (Parameter item in consultaPortal.Headers)
                    {
                        Log += item.Name.ToString() + ":" + item.Value.ToString() + "\r\n";
                    }
                
                    if (consultaPortal.Data != null)
                    {
                        Log += "numeroDUE: " + consultaPortal.Data.numeroDUE + "\r\n";
                        Log += "numeroRUC: " + consultaPortal.Data.numeroRUC + "\r\n";
                        Log += "situacaoDUE: " + consultaPortal.Data.situacaoDUE.ToString() + "\r\n";
                        Log += "dataSituacaoDUE: " + consultaPortal.Data.dataSituacaoDUE + "\r\n";
                        Log += "indicadorBloqueio: " + consultaPortal.Data.indicadorBloqueio.ToString() + "\r\n";
                        Log += "controleAdministrativo: " + consultaPortal.Data.controleAdministrativo.ToString() + "\r\n";
                        Log += "uaEmbarque: " + consultaPortal.Data.uaEmbarque + "\r\n";
                        Log += "uaDespacho: " + consultaPortal.Data.uaDespacho + "\r\n";
                        Log += "codigoRecintoAduaneiroDespacho: " + consultaPortal.Data.codigoRecintoAduaneiroDespacho + "\r\n";
                        Log += "codigoRecintoAduaneiroEmbarque: " + consultaPortal.Data.codigoRecintoAduaneiroEmbarque + "\r\n";
                    
                        //Log += "coordenadasDespacho: " + consultaPortal.Data.coordenadasDespacho + "\r\n";
                        int contador = 0;
                        /*
                        if (consultaPortal.Data.declarante != null)
                        {
                            foreach (var item in consultaPortal.Data.declarante)
                            {
                                Log += "declarante[" + contador.ToString() + "]" + consultaPortal.Data.declarante[contador] + "\r\n";
                                contador++;
                            }
                        
                        }
                     
                        contador = 0;
                        if (consultaPortal.Data.exportadores != null)
                        {
                            foreach (var item in consultaPortal.Data.exportadores)
                            {
                                Log += "exportadores[" + contador.ToString() + "]: " + item + "\r\n";
                                contador++;
                            }
                        }
                     
                        contador = 0;
                     
                        if (consultaPortal.Data.situacaoCarga != null)
                        {
                            foreach (var item in consultaPortal.Data.situacaoCarga)
                            {
                                Log += "situacaoCarga[" + contador.ToString() + "]: " + item.ToString() + "\r\n";
                                contador++;
                            }
                        }
                 
                    
                    }
                    */


                    due.webHooksContigencia(consultaPortal);
                    //if (icContigente == 0)
                    // due.AlimentarRetornoDespacho(idDUE, consultaPortal);
                    //due.AlimentarRetornoAcompanhamentoDUE(idDUE, icContigente, consultaPortal);
                    return true;
                }
            }
            catch (Exception ex)
            {
                //BibliotecaRobot.GerarLog(ex, "RealizarConsulta");
                //Email email = new Email();
                //email.EnviaEmailErro("fabriciocardoso@mdlcomex.com.br;fabricioisidro@mdlcomex.com.br", "Erro inesperado ao gravar o status da DUE", "Problema inesperado ao inserir histório de consulta da DUE: " + idDUE.ToString() + " " + erroAutentica + " \nMensagem: " + ex.Message);
                return true;
            }
        }

        

        public bool RealizarConsultaLPCO(int idLPCO, int icContigente, string nrLPCO, IRestResponse<ExportRobo.Model.PortalUnicoSiscomex.RetornoAutenticacao> Autentica)
        {
            try
            {
                PortalUnicoSiscomex portal = new PortalUnicoSiscomex();
                IRestResponse<PortalUnicoSiscomex.RetornoConsultaLPCO> consultaPortal = portal.ConsultarLPCO(nrLPCO, 0 /*, Autentica*/);
                if (consultaPortal == null)
                {
                    return false;
                }

                Lpco lpco = new Model.Lpco();
                if (consultaPortal.ErrorException != null || consultaPortal.StatusCode.ToString() != "OK")
                {

                    if (consultaPortal.Content.Contains("é inválido")) {
                        //lpco.AtualizaLPCOInvalida(idLPCO);
                        lpco.AtualizaLPCOInvalidaNovo(idLPCO, nrLPCO);

                    }

                    string Log = "Data do processamento: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "\r\n";
                    Log += "LPCO: " + nrLPCO + "\r\n";
                    Log += "Status Code: " + consultaPortal.StatusCode.ToString() + "\r\n";
                    Log += "Response Status: " + consultaPortal.ResponseStatus.ToString() + "\r\n";
                    //Log += consultaPortal.ErrorException.Message + "\r\n";
                    if (consultaPortal.ErrorException != null)
                    {
                        Log += consultaPortal.ErrorException.InnerException.Message + "\r\n";
                    }
                    Log += consultaPortal.Content + "\r\n";
                    string conteudoArquivoTexto = String.Empty;
                    string caminho = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\LogPortalUnicoSiscomex\\" + Environment.MachineName + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                    Directory.CreateDirectory(Path.GetDirectoryName(caminho));
                    if (File.Exists(caminho))
                    {
                        conteudoArquivoTexto = File.ReadAllText(caminho);
                    }
                    string ConteudoArquivoLog = Log + "\r\n \r\n \r\n" + conteudoArquivoTexto;
                    File.WriteAllText(caminho, ConteudoArquivoLog);
                    return false;
                }
                else
                {

                    
                    if (icContigente == 0)
                        lpco.AlimentarRetornoLPCO(idLPCO, consultaPortal);
                    lpco.AlimentarRetornoAcompanhamentoLPCO(idLPCO, nrLPCO, icContigente, consultaPortal);
                    return true;
                }
            }
            catch (Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "RealizarConsulta");
                return false;
            }
        }
    }
}
