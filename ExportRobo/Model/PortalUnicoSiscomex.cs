using ExportRobo.DataBase;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;


namespace ExportRobo.Model
{
    public class PortalUnicoSiscomex : Geral
    {
        Model1Container db = new Model1Container();
        string modoCertificado = ConfigurationSettings.AppSettings["modoCertificado"].ToString();
        public PortalUnicoSiscomex()
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, errors) => true;
            string Parametro = (from p in (new Model1Container()).PARAMETRO
                                where p.SG_MODULO == "WMS"
                                   && p.NM_PARAMETRO == "PORTAL UNICO - PRODUÇÃO"
                                select p.VR_PARAMETRO).FirstOrDefault();
            Homologacao = (Parametro != "1");
        }

        public bool Homologacao = false;
        public string Perfil = "IMPEXP";
        private static string UrlHomologacao = "https://val.portalunico.siscomex.gov.br";
        private static string UrlProducao = "https://portalunico.siscomex.gov.br";


        private string UrlBase()
        {
            return Homologacao ? UrlHomologacao : UrlProducao;
        }
        public class EnvioAutenticacao
        {
            public string RoleType { get; set; } //Perfil para o qual se deseja efetuar a autenticação.
            /*
            IMPEXP	   Declarante importador/exportador
            DEPOSIT	   Depositário
            OPERPORT   Operador Portuário
            TRANSPORT  Transportador
            AGEREMESS  Remessa Expressa/Correio
            AJUDESPAC  Ajudante de Despachante
            HABILITAD  Habilitador
            PUBLICO	   Público 
            */
        }
        public class retornaListaParametro
        {
            public string NM_PARAMETRO { get; set; }
            public string VR_PARAMETRO { get; set; }
        }
        public class RetornoAutenticacao
        {
            public string SetToken { get; set; } // JSON Web Token (JWT) contendo as informações do usuário. Conforme o padrão JWT, esse token poderá ser decodificado (Base64) a fim de se extrair as informações do usuário para que as mesmas sejam utilizadas na aplicação cliente. O token é assinado digitalmente pelo servidor e verificado a cada requisição, garantindo a sua inviolabilidade.
            public string XCSRFToken { get; set; } //Token de prevenção contra ataques CSRF (Cross-Site Request Forgery). Ao contrário do JWT, esse token é criptografado e pode ser decodificado apenas no servidor. Esse token possui um tempo de vida de 60 minutos. A cada nova requisição, o token é regerado pelo servidor a fim de atualizar o seu tempo de expiração.
            public string XCSRFExpiration { get; set; } //Data de expiração do X-CSRF-Token, em milisegundos. Após essa data, o token não será mais aceito no servidor.
        }
        public Boolean GetAtualizarParametro(string nmParametro, string valorParametro)
        {

            int? cdParametro = (from p in db.PARAMETRO
                                where p.NM_PARAMETRO == nmParametro
                                select p.CD_PARAMETRO).FirstOrDefault();

            PARAMETRO editar = db.PARAMETRO.Single(x => x.CD_PARAMETRO == cdParametro);
            editar.VR_PARAMETRO = valorParametro;
            db.SaveChanges();

            return true;
        }

        public static IRestResponse<RetornoAutenticacao> Autenticacao;

        private static bool TokenCsrfValido(string token, string expiracao)
        {
            if (string.IsNullOrWhiteSpace(token) || !long.TryParse(expiracao, out var milissegundos))
                return false;

            try
            {
                return DateTimeOffset.FromUnixTimeMilliseconds(milissegundos) > DateTimeOffset.UtcNow.AddMinutes(1);
            }
            catch (ArgumentOutOfRangeException)
            {
                return false;
            }
        }

        private void SalvarParametrosAutenticacao(Dictionary<string, string> valores)
        {
            using (var banco = new Model1Container())
            {
                var nomes = valores.Keys.ToArray();
                var parametros = banco.PARAMETRO.Where(p => nomes.Contains(p.NM_PARAMETRO)).ToList();
                if (parametros.Count != valores.Count)
                    throw new InvalidOperationException("Parâmetros de autenticação do Portal não encontrados.");

                foreach (var parametro in parametros)
                    parametro.VR_PARAMETRO = valores[parametro.NM_PARAMETRO];

                banco.SaveChanges();
            }
        }

        private void AtualizarTokenResposta(IRestResponse response, string tokenUtilizado)
        {
            if (response?.Headers == null || string.IsNullOrWhiteSpace(tokenUtilizado))
                return;

            string csrf = response.Headers.FirstOrDefault(h =>
                string.Equals(h.Name, "X-CSRF-Token", StringComparison.OrdinalIgnoreCase))?.Value?.ToString();
            string expiracao = response.Headers.FirstOrDefault(h =>
                string.Equals(h.Name, "X-CSRF-Expiration", StringComparison.OrdinalIgnoreCase))?.Value?.ToString();

            if (!TokenCsrfValido(csrf, expiracao))
                return;

            using (var banco = new Model1Container())
            {
                var nomes = new[] { "NM_TOKEN_PORTAL_UNICO", "NM_X_CSRF_TOKEN_PORTAL_UNICO", "NM_X_CSRF_EXPIRATION_PORTAL_UNICO" };
                var parametros = banco.PARAMETRO.Where(p => nomes.Contains(p.NM_PARAMETRO)).ToList();
                var tokenBanco = parametros.FirstOrDefault(p => p.NM_PARAMETRO == nomes[0]);
                var csrfBanco = parametros.FirstOrDefault(p => p.NM_PARAMETRO == nomes[1]);
                var expiracaoBanco = parametros.FirstOrDefault(p => p.NM_PARAMETRO == nomes[2]);
                if (tokenBanco?.VR_PARAMETRO != tokenUtilizado || csrfBanco == null || expiracaoBanco == null)
                    return;

                long expiracaoAtual;
                long expiracaoNova = long.Parse(expiracao);
                if (long.TryParse(expiracaoBanco.VR_PARAMETRO, out expiracaoAtual) && expiracaoNova <= expiracaoAtual)
                    return;

                csrfBanco.VR_PARAMETRO = csrf;
                expiracaoBanco.VR_PARAMETRO = expiracao;
                banco.SaveChanges();
            }

            if (Autenticacao?.Data?.SetToken == tokenUtilizado)
            {
                Autenticacao.Data.XCSRFToken = csrf;
                Autenticacao.Data.XCSRFExpiration = expiracao;
            }
        }

        public void Autenticar(bool forcarNovaAutenticacao = false)
        {
            try
            {
                if (!forcarNovaAutenticacao)
                {
                    List<retornaListaParametro> parametros;
                    using (var banco = new Model1Container())
                    {
                        parametros = banco.PARAMETRO
                            .Where(p => p.NM_PARAMETRO == "NM_TOKEN_PORTAL_UNICO" ||
                                        p.NM_PARAMETRO == "DT_TOKEN_PORTAL_UNICO" ||
                                        p.NM_PARAMETRO == "NM_X_CSRF_TOKEN_PORTAL_UNICO" ||
                                        p.NM_PARAMETRO == "NM_X_CSRF_EXPIRATION_PORTAL_UNICO")
                            .Select(p => new retornaListaParametro { NM_PARAMETRO = p.NM_PARAMETRO, VR_PARAMETRO = p.VR_PARAMETRO })
                            .ToList();
                    }

                    string token = parametros.FirstOrDefault(p => p.NM_PARAMETRO == "NM_TOKEN_PORTAL_UNICO")?.VR_PARAMETRO;
                    string dataTexto = parametros.FirstOrDefault(p => p.NM_PARAMETRO == "DT_TOKEN_PORTAL_UNICO")?.VR_PARAMETRO;
                    string csrf = parametros.FirstOrDefault(p => p.NM_PARAMETRO == "NM_X_CSRF_TOKEN_PORTAL_UNICO")?.VR_PARAMETRO;
                    string expiracao = parametros.FirstOrDefault(p => p.NM_PARAMETRO == "NM_X_CSRF_EXPIRATION_PORTAL_UNICO")?.VR_PARAMETRO;
                    DateTime dataToken;
                    bool dataValida = DateTime.TryParse(dataTexto, System.Globalization.CultureInfo.GetCultureInfo("pt-BR"),
                        System.Globalization.DateTimeStyles.None, out dataToken);

                    if (!string.IsNullOrWhiteSpace(token) && dataValida &&
                        dataToken.AddMinutes(50) > DateTime.Now && TokenCsrfValido(csrf, expiracao))
                    {
                        if (BibliotecaRobot.Certificado == null)
                            BibliotecaRobot.Certificado = CarregarCertificado();
                        if (BibliotecaRobot.Certificado == null)
                        {
                            Autenticacao = null;
                            return;
                        }

                        Autenticacao = new RestResponse<RetornoAutenticacao>
                        {
                            Data = new RetornoAutenticacao
                            {
                                SetToken = token,
                                XCSRFToken = csrf,
                                XCSRFExpiration = expiracao
                            }
                        };
                        return;
                    }
                }

                if (BibliotecaRobot.Certificado == null)
                    BibliotecaRobot.Certificado = CarregarCertificado();
                if (BibliotecaRobot.Certificado == null)
                {
                    Autenticacao = null;
                    return;
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                var client = new RestClient(UrlBase() + "/portal/api/autenticar");
                client.ClientCertificates = new X509CertificateCollection(BibliotecaRobot.Certificado);
                client.Timeout = 120000;
                var request = new RestRequest(Method.POST);
                request.Timeout = 120000;
                request.RequestFormat = DataFormat.Json;
                request.AddHeader("Role-Type", Perfil);
                var response = client.Execute<RetornoAutenticacao>(request);

                if (response == null || !response.IsSuccessful || response.Headers == null)
                {
                    Autenticacao = null;
                    return;
                }

                if (response.Data == null)
                    response.Data = new RetornoAutenticacao();
                response.Data.SetToken = response.Headers.FirstOrDefault(h =>
                    string.Equals(h.Name, "Set-Token", StringComparison.OrdinalIgnoreCase))?.Value?.ToString();
                response.Data.XCSRFToken = response.Headers.FirstOrDefault(h =>
                    string.Equals(h.Name, "X-CSRF-Token", StringComparison.OrdinalIgnoreCase))?.Value?.ToString();
                response.Data.XCSRFExpiration = response.Headers.FirstOrDefault(h =>
                    string.Equals(h.Name, "X-CSRF-Expiration", StringComparison.OrdinalIgnoreCase))?.Value?.ToString();

                if (string.IsNullOrWhiteSpace(response.Data.SetToken) ||
                    !TokenCsrfValido(response.Data.XCSRFToken, response.Data.XCSRFExpiration))
                {
                    Autenticacao = null;
                    return;
                }

                SalvarParametrosAutenticacao(new Dictionary<string, string>
                {
                    ["NM_TOKEN_PORTAL_UNICO"] = response.Data.SetToken,
                    ["DT_TOKEN_PORTAL_UNICO"] = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                    ["NM_X_CSRF_TOKEN_PORTAL_UNICO"] = response.Data.XCSRFToken,
                    ["NM_X_CSRF_EXPIRATION_PORTAL_UNICO"] = response.Data.XCSRFExpiration
                });
                Autenticacao = response;
            }
            catch (Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "Autenticar");
                Autenticacao = null;
            }
        }

        private bool AtualizarAutenticacaoAposNaoAutorizado(string tokenAnterior, string csrfAnterior)
        {
            Autenticar();
            if (Autenticacao?.Data != null &&
                Autenticacao.Data.SetToken == tokenAnterior && Autenticacao.Data.XCSRFToken == csrfAnterior)
                Autenticar(true);

            return Autenticacao?.Data != null;
        }

        public void ListarCertificados()
        {
            try
            {

                X509Store store = new X509Store(modoCertificado == "local" ? StoreLocation.CurrentUser : StoreLocation.LocalMachine);
                store.Open(OpenFlags.OpenExistingOnly);
                foreach (X509Certificate2 item in store.Certificates)
                {
                    if (item.HasPrivateKey && (item.NotBefore < DateTime.Now) && (item.NotAfter > DateTime.Now))
                    {
                        //combo.Items.Add(@item.GetNameInfo(X509NameType.SimpleName, false));
                    }
                }

                store.Close();
            }
            catch (Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "Listar certificados");
            }
        }

        public X509Certificate2Collection CarregarCertificado()
        {
            try
            {

                X509Store store = new X509Store(modoCertificado == "local" ? StoreLocation.CurrentUser : StoreLocation.LocalMachine);
                store.Open(OpenFlags.OpenExistingOnly);
                X509Certificate2 certificado = null;
                foreach (X509Certificate2 item in store.Certificates)
                {
                    if (item.GetNameInfo(X509NameType.SimpleName, false) == nmCertificado)
                    {
                        certificado = item;
                    }
                }
                if (certificado != null)
                {
                    return new X509Certificate2Collection(certificado);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public class Entidade
        {
            public string numero { get; set; }
            public string tipo { get; set; }
        }

        public class RetornoConsulta
        {
            public string numeroDUE { get; set; }
            public string numeroRUC { get; set; }
            public decimal situacaoDUE { get; set; }
            public string dataSituacaoDUE { get; set; }
            public decimal indicadorBloqueio { get; set; }
            public decimal controleAdministrativo { get; set; }
            public string uaEmbarque { get; set; }
            public string uaDespacho { get; set; }
            public string responsavelUADespacho { get; set; }
            public string codigoRecintoAduaneiroDespacho { get; set; }
            public string codigoRecintoAduaneiroEmbarque { get; set; }
            public string latitudeDespacho { get; set; }
            public string longitudeDespacho { get; set; }
            public Entidade declarante { get; set; }
            public List<Entidade> exportadores { get; set; }
            public List<decimal> situacaoCarga { get; set; }
            
            

        }
        /*
        public class RetornoConsultaLPCO
        {
            public string id { get; set; }
            public string descricao { get; set; }

        }
        */
        public class RetornoPedidoConsultaLPCO
        {
            public string numero { get; set; }
            public DateTime dataRegistro { get; set; }
            public string situacao { get; set; }
            public string codigoModelo { get; set; }
            public string nome { get; set; }
            public string ncm { get; set; }
            public string importadorExportador { get; set; }
            public DateTime dataFimVegencia { get; set; }
            public DateTime dueEmDespacho { get; set; }
            public string dueVinculada { get; set; }

        }
        public class ListaFormulario
        {
            public string codigo { get; set; }
            public string nome { get; set; }
            public string unidadeMedida { get; set; }
            public string tipo { get; set; }
            public ValidacaoCampos validacao { get; set; }

        }
        public class RetornoFormulario
        {
            public Modelo modelo { get; set; }
            public List<ListaFormulario> listaCamposFormulario { get; set; }
            //public List<ListaFormulario> listaCamposNcm { get; set; }

            public Boolean permiteMultiplosCpfCnpjExportador { get; set; }

        }
        public class retornoAtributos
        {
            public string codigo { get; set; }
            public List<string> listaValor { get; set; }
            public string unidadeMedida { get; set; }

        }
        public class retornolistaNCM
        {
            public string ncm { get; set; }
            public int numeroItem { get; set; }
            public List<retornoAtributos> listaCamposNcm { get; set; }
            public List<Atributos> listaAtributosNcm { get; set; }
        }

        public class RetornoSituacao
        {
            public string id { get; set; }
            public string descricao { get; set; }
            

        }
        public class Saldo
        {
            public string titulo { get; set; }
            public decimal saldoQuantidadeEstatistica { get; set; }
        }
       
        public class Atributos
        {
            public string codigo { get; set; }
            public List<string> listaValor { get; set; }


        }
        public class listaFormulario
        {
            public string codigo { get; set; }
            public List<string> listaValor { get; set; }
        }

        public class listaNCM
        {
            public string ncm { get; set; }
            public List<Atributos> listaCamposNcm { get; set; }
            public List<Atributos> listaAtributosNcm { get; set; }
            public string unidadeMedidaComercializada { get; set; }
        }
        public class Modelo
        {
            public string orgaoAnuente { get; set; }
            public string codigo { get; set; }
            public string nome { get; set; }
            public string informacaoExportador { get; set; }
            public Boolean exibirInformacaoAdicional { get; set; }

        }
        public class Dominio
        {
            public string id { get; set; }
            public string descricao { get; set; }
        }
        public class ValidacaoCampos
        {
            public Boolean obrigatorio { get; set; }
            public Boolean permiteMultiplosValores { get; set; }
            public string mascara { get; set; }
            public int? tamanhoMaximo { get; set; }
            public int? qtdCasasDecimais { get; set; }
            public List<Dominio> dominios { get; set; }
        }
        public class ListaFormularioLPCO
        {
            public string codigo { get; set; }
            public List<string> listaValor { get; set; }

        }
        public class RetornoFormularioLPCO
        {
            public Modelo modelo { get; set; }
            public List<ListaFormularioLPCO> listaCamposFormulario { get; set; }
            //public List<ListaFormulario> listaCamposNcm { get; set; }

            public Boolean permiteMultiplosCpfCnpjExportador { get; set; }

        }
        public class ListaVinculos
        {
            public string dataVinculo { get; set; }
            public string numeroDocumento { get; set; }
            public int numeroDocumentoItem { get; set; }
            public decimal quantidadeUnidadeEstatistica { get; set; }

        }
        public class RetornoConsultaLPCO
        {
            
            
            public string numero { get; set; }
            public string codigoModelo { get; set; }
            public string orgao { get; set; }
            public RetornoSituacao situacao { get; set; }
            public string dataSituacaoAtual { get; set; }
            public string importadorExportador { get; set; }
            public List<retornolistaNCM> listaNcm { get; set; }
            public List<ListaFormularioLPCO> listaCamposFormulario { get; set; }
            public List<ListaVinculos> listaVinculos { get; set; }
            public List<Saldo> saldos { get; set; }

        }
        class Widget
        {
            public string ID
            {
                get;
                set;
            }
        }
        public IRestResponse<RetornoConsulta> Consultar(string DUE, int? contAutentica /*, IRestResponse<RetornoAutenticacao> Autentica*/)
        {
            try
            {
                contAutentica = (contAutentica ?? 0) + 1;
                // L? o par mais recente do banco, pois outro sistema pode ter renovado o CSRF.
                Autenticar();
                if (Autenticacao?.Data == null || BibliotecaRobot.Certificado == null)
                    return null;

                string tokenUtilizado = Autenticacao.Data.SetToken;
                string csrfUtilizado = Autenticacao.Data.XCSRFToken;
                var client = new RestClient(UrlBase() + "/due/api/ext/due/consultarDadosResumidosDUE");
                client.ClientCertificates = new X509CertificateCollection(BibliotecaRobot.Certificado);
                var request = new RestRequest(Method.GET);
                request.RequestFormat = DataFormat.Json;
                request.AddHeader("Role-Type", Perfil);
                request.AddHeader("Authorization", tokenUtilizado);
                request.AddHeader("X-CSRF-Token", csrfUtilizado);
                request.AddParameter("numero", DUE.Trim());
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                IRestResponse<RetornoConsulta> response = client.Execute<RetornoConsulta>(request);
                if (response == null)
                    return null;

                AtualizarTokenResposta(response, tokenUtilizado);
                if (response.StatusCode == HttpStatusCode.Unauthorized && contAutentica <= 3 &&
                    AtualizarAutenticacaoAposNaoAutorizado(tokenUtilizado, csrfUtilizado))
                    return Consultar(DUE, contAutentica);

                if (response.StatusCode == HttpStatusCode.OK)
                    response.Data = SimpleJson.DeserializeObject<RetornoConsulta>(response.Content);
                return response;
            }
            catch (Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "Consultar");
                return null;
            }
        }

        public IRestResponse<RetornoConsultaLPCO> ConsultarLPCO(string nrLPCO, int? contAutentica /*, IRestResponse<RetornoAutenticacao> Autentica*/)
        {
            try
            {
                contAutentica = (contAutentica ?? 0) + 1;
                Autenticar();
                if (Autenticacao?.Data == null || BibliotecaRobot.Certificado == null)
                    return null;

                string tokenUtilizado = Autenticacao.Data.SetToken;
                string csrfUtilizado = Autenticacao.Data.XCSRFToken;
                var client = new RestClient(UrlBase() + "/talpco/api/ext/lpco/" + nrLPCO);
                client.ClientCertificates = new X509CertificateCollection(BibliotecaRobot.Certificado);
                var request = new RestRequest(Method.GET);
                request.RequestFormat = DataFormat.Json;
                request.AddHeader("Role-Type", Perfil);
                request.AddHeader("Authorization", tokenUtilizado);
                request.AddHeader("X-CSRF-Token", csrfUtilizado);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                IRestResponse<RetornoConsultaLPCO> response = client.Execute<RetornoConsultaLPCO>(request);
                if (response == null)
                    return null;

                AtualizarTokenResposta(response, tokenUtilizado);
                if (response.StatusCode == HttpStatusCode.Unauthorized && contAutentica <= 3 &&
                    AtualizarAutenticacaoAposNaoAutorizado(tokenUtilizado, csrfUtilizado))
                    return ConsultarLPCO(nrLPCO, contAutentica);

                if (response.StatusCode == HttpStatusCode.OK)
                    response.Data = SimpleJson.DeserializeObject<RetornoConsultaLPCO>(response.Content);
                return response;
            }
            catch (Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "ConsultarLPCO");
                return null;
            }
        }

        public IRestResponse<RetornoConsultaLPCO> ConsultarPedidoLPCO(string nrLPCO, IRestResponse<RetornoAutenticacao> Autentica, int tentativa = 0)
        {
            try
            {
                Autenticar();
                if (Autenticacao?.Data == null || BibliotecaRobot.Certificado == null)
                    return null;
                Autentica = Autenticacao;
                string tokenUtilizado = Autentica.Data.SetToken;
                string csrfUtilizado = Autentica.Data.XCSRFToken;
                string UrlAutenticacao = UrlBase() + "/talpco/api/ext/lpco/" + nrLPCO;
                RestClient client = new RestClient(UrlAutenticacao);
                RestRequest request = new RestRequest(Method.GET);
                request.RequestFormat = DataFormat.Json;

                client.ClientCertificates = new X509CertificateCollection(BibliotecaRobot.Certificado);
                request.AddHeader("Role-Type", Perfil);
                request.AddHeader("Authorization", tokenUtilizado);
                request.AddHeader("X-CSRF-Token", csrfUtilizado);
                //request.AddHeader("Content-Type", "application/json");
                //request.AddHeader("Content-Type", "application/xml");


                request.AddParameter("numero", nrLPCO.TrimEnd(' ').TrimStart(' '));
                request.AddParameter("dataRegistro", "17/09/2018");
                request.AddParameter("situacao", "Para análise");
                request.AddParameter("nome", "Licença mapa");
                request.AddParameter("mc,", "01012100");
                request.AddParameter("importadorExportador", "00000000000191");
                request.AddParameter("dataFimVigencia", "17/09/2018");
                request.AddParameter("dueEmDespacho", "17/09/2018");
                request.AddParameter("dueVinculada", "");
                //= new IRestResponse<RetornoConsulta>;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                IRestResponse<RetornoConsultaLPCO> response = client.Execute<RetornoConsultaLPCO>(request);
                if (response == null)
                    return null;
                AtualizarTokenResposta(response, tokenUtilizado);
                if (response.StatusCode == HttpStatusCode.Unauthorized && tentativa < 1 &&
                    AtualizarAutenticacaoAposNaoAutorizado(tokenUtilizado, csrfUtilizado))
                    return ConsultarPedidoLPCO(nrLPCO, null, tentativa + 1);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    response.Data = SimpleJson.DeserializeObject<RetornoConsultaLPCO>(response.Content);
                    //Dictionary<string, Widget> resp = SimpleJson.DeserializeObject<Dictionary<string, Widget>>(response.Content);
                    //RetornoConsulta resp = SimpleJson.DeserializeObject<RetornoConsulta>(response.Content);
                }

                return response;
            }
            catch (Exception ex)
            {
                BibliotecaRobot.GerarLog(ex, "Consultar");
                return null;
            }
        }

    }
}
