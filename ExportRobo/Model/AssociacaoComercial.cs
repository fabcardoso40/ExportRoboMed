using System;
using System.Collections.Generic;
using System.Linq;
using ExportRobo.DataBase;
using System.Net.Http;
using Newtonsoft.Json;

namespace ExportRobo.Model
{
    class AssociacaoComercial
    {
        Model1Container db = new Model1Container();

        //------------------------------------- Ambiente de PRODUCAO 
        string endConsultaCertificado = "https://goevo.acs.org.br/API/v1/?ACSantosPRD/StatusCertificado";
        string endConsultaPdfCertificado = "https://goevo.acs.org.br:8220/API/v1/?ACSantosPRD/Certificado/GetCertificadoPdf";


        //------------------------------------- Ambiente de TESTE 
        //string endConsultaCertificado = "https://goevo.acs.org.br:8220/API/v1/?ACSantosDEV/StatusCertificado";
        //string endConsultaPdfCertificado = "https://goevo.acs.org.br:8220/API/v1/?ACSantosDEV/Certificado/GetCertificadoPdf";
        


        public class RetornoConsulta
        {
            public string Code { get; set; }
            public string Status { get; set; }
            public string Errorcode { get; set; }
            public string Errormsg { get; set; }
            public List<Content> Content { get; set; }
        }

        public class Content
        {
            public string protocolo_certificado { get; set; }
            public string certificado { get; set; }
            public string status { get; set; }
            public bool? certificado_finalizado { get; set; }
            public string valor_financeiro { get; set; }

        }

        public class CertificadoConsulta
        {
            public string protocolo_declaracao { get; set; }
            public int cdCertificado { get; set; }
        }

        public string buscarChaveApi()
        {
            return (from p in db.PARAMETRO
                    where p.NM_PARAMETRO == "NR_CHAVE_API_CERTIFICADO_ORIGEM" //NR_CHAVE_API_CERTIFICADO_ORIGEM_TESTE || NR_CHAVE_API_CERTIFICADO_ORIGEM
                    select p.VR_PARAMETRO).FirstOrDefault();
        }


        public List<CertificadoConsulta> ConsultasCertificadoACS()
        {
            try
            {

                List<CertificadoConsulta> _query;

                _query = (from co in db.CERTIFICADO_ORIGEM_AC
                          where co.NR_PROTOCOLO_CERTIFICADO != null && co.NR_PROTOCOLO != null && co.NR_CERTIFICADO == null && co.DT_CANCELADO == null
                          select new CertificadoConsulta
                          {
                              protocolo_declaracao = co.NR_PROTOCOLO_CERTIFICADO,
                              cdCertificado = co.CD_CERTIFICADO
                          }).ToList();


                return _query;


            }
            catch(Exception e)
            {
                return null;
            }          

        }


        public Boolean retornoACS(int cdCertificado, string nrProtocolo)
        {
            try
            {
                string chaveAPIAC = buscarChaveApi();
                
                string UrlConsultaCertificado = endConsultaCertificado;

                var clientCert = new  HttpClient();

                var requestCert = new HttpRequestMessage(HttpMethod.Post, UrlConsultaCertificado);
                requestCert.Headers.Add("goevo_app_tptoken", chaveAPIAC);

                var dataCert = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("protocolo_certificado",nrProtocolo),
                        };
                

                var content = new FormUrlEncodedContent(dataCert);
                requestCert.Content = content;


                var responseCert = clientCert.SendAsync(requestCert).GetAwaiter().GetResult();

                responseCert.EnsureSuccessStatusCode();


                string responseContent = responseCert.Content.ReadAsStringAsync().GetAwaiter().GetResult();


                RetornoConsulta retornoCert = JsonConvert.DeserializeObject<RetornoConsulta>(responseContent);

                if (retornoCert.Status == "OK")
                {
                    CERTIFICADO_ORIGEM_AC atualizarCert = db.CERTIFICADO_ORIGEM_AC.FirstOrDefault(y => y.CD_CERTIFICADO == cdCertificado);

                    if (atualizarCert != null)
                    {
                        atualizarCert.STATUS_CERTIFICADO = retornoCert.Content.FirstOrDefault().status;

                        if (retornoCert.Content.FirstOrDefault().certificado != "")
                        {
                            string vlCertificado = retornoCert.Content.FirstOrDefault().valor_financeiro;
                            decimal vlCertificadoDecimal = 0;
                            if (vlCertificado == null || vlCertificado == "")
                                vlCertificadoDecimal = 0;
                            else
                                vlCertificadoDecimal = Convert.ToDecimal(vlCertificado);

                            atualizarCert.NR_CERTIFICADO = retornoCert.Content.FirstOrDefault().certificado;
                            atualizarCert.VL_CERTIFICADO_AC = vlCertificadoDecimal;
                            if (retornoCert.Content.FirstOrDefault().status == "FINALIZADO")
                            {
                                atualizarCert.SG_STATUS = 4;
                                atualizarCert.DT_CONCLUSAO_CERTIFICADO = DateTime.Now;
                            }
                            else
                                atualizarCert.SG_STATUS = 3;
                        }

                        db.SaveChanges();
                        //Pegar o Pdf do certificado
                        string urlEndConsultaPdfCertificado = endConsultaPdfCertificado;


                    }

                    return true;


                }
                else
                {
                    return false;
                }


            }
            catch (Exception e)
            {
                return false;
            }
        }

    }
}
