using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using ExportRobo.Model;

namespace ExportRobo.Model
{
    static class BibliotecaRobot
    {
        
        public static Boolean ExibirMensagem = true;

        public static X509Certificate2Collection Certificado;

        public static void GerarLog(Exception Excecao, string Rotina)
        {
            return;
            string Erro = "Ocorreu um erro durante a rotina: '" + Rotina + " - " + Excecao.TargetSite.Name + "'\r\n" + Excecao.Message;
            if (Excecao.InnerException != null)
            {
                Erro += "\r\n" + Excecao.InnerException.Message;
            }
            if (Excecao.StackTrace != null && Excecao.StackTrace != "")
            {
                Erro += "\r\n" + Excecao.StackTrace;
            }
            GerarLog(Erro);
        }

                
        public static void GerarLog(string Log)
        {
            int error = 0;
            do
            {
                try
                {
                    Geral geral = new Geral();
                    string conteudoArquivoTexto = String.Empty;
                    string caminho = geral.CriaPastaDoc(null, 0, "D", "ERRO") + "\\APP\\LogPortalUnicoSiscomex" + DateTime.Now.ToString("yyyyMMdd") + ".txt";
                    var dirDOC = new DirectoryInfo(geral.CriaPastaDoc(null, 0, "D", "ERRO") + "\\APP");
                    if (dirDOC.Exists == false)
                    {
                        dirDOC.Create();
                        dirDOC.Attributes = FileAttributes.Normal;
                    }

                    if (File.Exists(caminho))
                    {
                        conteudoArquivoTexto = File.ReadAllText(caminho);
                    }
                    string ConteudoArquivoLog = DateTime.Now.ToString("dd/MM/yyyy hh:mm") + Log + "\r\n \r\n \r\n" + conteudoArquivoTexto;
                    File.WriteAllText(caminho, ConteudoArquivoLog);
                    error = 0;
                }
                catch (Exception e)
                {
                    
                    if (error > 3)
                    {
                        Email email = new Email();
                        email.EnviaEmailErro("fabriciocardoso@mdlcomex.com.br", "Erro Robô exportação", e.Message);
                    }
                    Thread.Sleep(1000);
                    error++;
                }
            }
            while (error != 0);
            
        }
    }
}