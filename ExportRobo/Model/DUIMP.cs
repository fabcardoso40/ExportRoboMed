using ExportRobo.DataBase;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExportRobo.Model
{
    class DUIMP
    {
        Model1Container db = new Model1Container();
        /*
       public async void InsereBulkInsert()
       {


           var filePath = "caminho_do_seu_arquivo.json";
           var chunkSize = 100; // Ajuste o tamanho do chunk conforme necessário



           var streamReader = new StreamReader(filePath);
           var json = await streamReader.ReadToEndAsync();
           var rootObject = JsonConvert.DeserializeObject<RootObject>(json);

           var batch = new List<TratamentoTributarioImportacao>();

           foreach (var item in rootObject.TratamentosTributariosImportacao)
           {
               batch.Add(item);

               if (batch.Count >= chunkSize)
               {
                   await db.BulkInsertAsync(batch);
                   batch.Clear();
               }
           }

           if (batch.Any())
           {
               await db.BulkInsertAsync(batch);
           }
           
    }
    */
        public void verificaArquivo(ref ProgressBar progresso, ref Label txt)
        {

            string jsonString = File.ReadAllText("c:\\temp\\ttce-importacao-dados-para-servico-duimp-atualizado-20240702.json");

            ImportacaoTratamentoTributario.Root output = Newtonsoft.Json.JsonConvert.DeserializeObject<ImportacaoTratamentoTributario.Root>(jsonString);

            progresso.Maximum = output.tratamentosTributariosImportacao.Count;
            progresso.Minimum = 0;
            progresso.Value = 0;
            int x = 1;
            
            foreach (var conteudo in output.tratamentosTributariosImportacao)
            {
                //if (progresso.Value < 4)
                //{
                //    progresso.Value++;
               //     continue;

                //}
                txt.Text = "LENDO TRATAMENTO TRIBUTARIO ";
                TRATAMENTOSTRIBUTARIOSIMPORTACAO tratamento = new TRATAMENTOSTRIBUTARIOSIMPORTACAO();
                tratamento.DATAGERACAO = Convert.ToDateTime(output.dataGeracao);
                db.TRATAMENTOSTRIBUTARIOSIMPORTACAO.Add(tratamento);
                db.SaveChanges();
                int idTTributario = tratamento.ID;
                txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString();
                Application.DoEvents();

                //insere na tabela de NCM
                TRATAMENTOSTRIBUTARIOS_NCM tratncm = new TRATAMENTOSTRIBUTARIOS_NCM();
                tratncm.TRATAMENTOSTRIBUTARIOSIMPORTACAOID = idTTributario;
                tratncm.APLICAINDICADORTODOSNCMS = conteudo.ncm.aplica.indicadorTodosNCMs;
                db.TRATAMENTOSTRIBUTARIOS_NCM.Add(tratncm);
                db.SaveChanges();
                int idNcm = tratncm.ID;
                //INSERE NA TABELA DE APLICACAO NCM
                foreach (var aplicancm in conteudo.ncm.aplica.ncms)
                {
                    TRATAMENTOSTRIBUTARIOS_APLICANCM aplicaNcm = new TRATAMENTOSTRIBUTARIOS_APLICANCM();
                    aplicaNcm.NCMID = idNcm;
                    aplicaNcm.CODIGO = aplicancm.codigo;
                    db.TRATAMENTOSTRIBUTARIOS_APLICANCM.Add(aplicaNcm);
                    txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString() + " NCM APLICADO: "+ aplicancm.codigo;
                    Application.DoEvents();
                    //A cada Mil salva no banco
                    if ((x > 1000))
                    {
                        db.SaveChanges();
                        x = 0;
                    }

                }
                db.SaveChanges();

                //INSERE NA TABELA DE EXECUTA NCM
                x = 1;
                foreach (var executancm in conteudo.ncm.excetua.ncms)
                {
                    TRATAMENTOSTRIBUTARIOS_EXCETUANCM executaNcm = new TRATAMENTOSTRIBUTARIOS_EXCETUANCM();
                    executaNcm.NCMID = idNcm;
                    executaNcm.CODIGO = executancm.codigo;
                    db.TRATAMENTOSTRIBUTARIOS_EXCETUANCM.Add(executaNcm);
                    txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString() + " NCM NÃO APLICADO: " + executancm.codigo;
                    Application.DoEvents();
                    //A cada Mil salva no banco
                    if ((x > 1000))
                    {
                        db.SaveChanges();
                        x = 0;
                    }
                    x++;
                }
                db.SaveChanges();

                //INSERE NA TABELA PAISESBLOCO
                TRATAMENTOSTRIBUTARIOS_PAISESBLOCOS paisBloco = new TRATAMENTOSTRIBUTARIOS_PAISESBLOCOS();
                paisBloco.TRATAMENTOSTRIBUTARIOSIMPORTACAOID = idTTributario;
                paisBloco.APLICAINDICADORTODOSPAISES = conteudo.paisesBlocos.aplica.indicadorTodosPaises;
                db.TRATAMENTOSTRIBUTARIOS_PAISESBLOCOS.Add(paisBloco);
                db.SaveChanges();
                int idPaisBloco = paisBloco.ID;

                txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString() + " PAISES BLOCOS";
                Application.DoEvents();
                x = 1;
                foreach (var aplicanpais in conteudo.paisesBlocos.aplica.paises)
                {
                    TRATAMENTOSTRIBUTARIOS_APLICAPAIS aplicaPais = new TRATAMENTOSTRIBUTARIOS_APLICAPAIS();
                    aplicaPais.PAISESBLOCOSID = idPaisBloco;
                    aplicaPais.CODIGO = aplicanpais.codigo;
                    aplicaPais.NOME = aplicanpais.nome;
                    db.TRATAMENTOSTRIBUTARIOS_APLICAPAIS.Add(aplicaPais);
                    
                    txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString() + " PAISES BLOCOS APLICA: " + aplicanpais.nome;
                    Application.DoEvents();
                    //A cada Mil salva no banco
                    if ((x > 1000))
                    {
                        db.SaveChanges();
                        x = 0;
                    }
                    x++;

                }
                db.SaveChanges();

                x = 1;
                foreach (var executapais in conteudo.paisesBlocos.excetua.paises)
                {
                    TRATAMENTOSTRIBUTARIOS_EXCETUAPAIS executaPais = new TRATAMENTOSTRIBUTARIOS_EXCETUAPAIS();
                    executaPais.PAISESBLOCOSID = idPaisBloco;
                    executaPais.CODIGO = string.IsNullOrEmpty(executapais.codigo) ? (int?)null : int.Parse(executapais.codigo);
                    executaPais.NOME = executapais.nome;
                    db.TRATAMENTOSTRIBUTARIOS_EXCETUAPAIS.Add(executaPais);
                    
                    txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString() + " PAISES BLOCOS EXECUTA: " + executapais.nome;
                    Application.DoEvents();
                    //A cada Mil salva no banco
                    if ((x > 1000))
                    {
                        db.SaveChanges();
                        x = 0;
                    }
                    x++;

                }
                db.SaveChanges();
                x = 1;
                foreach (var aplicabloco in conteudo.paisesBlocos.aplica.blocos)
                {
                    TRATAMENTOSTRIBUTARIOS_APLICABLOCO aplicaBloco = new TRATAMENTOSTRIBUTARIOS_APLICABLOCO();
                    aplicaBloco.PAISESBLOCOSID = idPaisBloco;
                    aplicaBloco.CODIGO = aplicabloco.codigo;
                    aplicaBloco.NOME = aplicabloco.nome;
                    db.TRATAMENTOSTRIBUTARIOS_APLICABLOCO.Add(aplicaBloco);

                    
                    txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString() + " PAISES BLOCOS APLICA: " + aplicabloco.nome;
                    Application.DoEvents();
                    //A cada Mil salva no banco
                    if ((x > 1000))
                    {
                        db.SaveChanges();
                        x = 0;
                    }
                    x++;
                }
                db.SaveChanges();
                x = 1;
                foreach (var executabloco in conteudo.paisesBlocos.excetua.blocos)
                {
                    TRATAMENTOSTRIBUTARIOS_EXCETUABLOCO executaBloco = new TRATAMENTOSTRIBUTARIOS_EXCETUABLOCO();
                    executaBloco.PAISESBLOCOSID = idPaisBloco;
                    executaBloco.CODIGO = executabloco.codigo.ToString();
                    executaBloco.NOME = executabloco.nome;
                    db.TRATAMENTOSTRIBUTARIOS_EXCETUABLOCO.Add(executaBloco);
                    
                    txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString() + " PAISES BLOCOS EXECUTA: " + executabloco.nome;
                    Application.DoEvents();
                    if ((x > 1000))
                    {
                        db.SaveChanges();
                        x = 0;
                    }
                    x++;
                }
                db.SaveChanges();

                //Pega o último registro
                TRATAMENTOSTRIBUTARIOS_TRATAMENTOTRIBUTARIO ultimoreg = db.TRATAMENTOSTRIBUTARIOS_TRATAMENTOTRIBUTARIO.OrderByDescending(e => e.ID).FirstOrDefault();
                int idTratTributario = ultimoreg == null ? 0 : ultimoreg.ID;
                int idAtributo = 0;
                int idMercadoria = 0;
                x = 1;

                foreach (var conteudotributo in conteudo.tratamentosTributarios)
                {
                    idTratTributario++;

                    TRATAMENTOSTRIBUTARIOS_TRATAMENTOTRIBUTARIO tratTributaria = new TRATAMENTOSTRIBUTARIOS_TRATAMENTOTRIBUTARIO();
                    tratTributaria.TRATAMENTOSTRIBUTARIOSIMPORTACAOID = idTTributario;
                    tratTributaria.FUNDAMENTOLEGALCODIGO = conteudotributo.fundamentoLegal.codigo;
                    tratTributaria.FUNDAMENTOLEGALNOME = conteudotributo.fundamentoLegal.nome;
                    tratTributaria.FUNDAMENTOLEGALOBRIGATORIEDADE = conteudotributo.fundamentoLegal.obrigatoriedade;
                    tratTributaria.FUNDAMENTOLEGALTIPO = conteudotributo.fundamentoLegal.tipo;

                    tratTributaria.TRIBUTOCODIGO = conteudotributo.tributo.codigo;
                    tratTributaria.TRIBUTONOME = conteudotributo.tributo.nome;
                    tratTributaria.REGIMECODIGO = conteudotributo.regime.codigo;
                    tratTributaria.REGIMENOME = conteudotributo.regime.nome;
                    tratTributaria.VIGENCIAINICIO = conteudotributo.vigencia.inicio;
                    tratTributaria.VIGENCIAFIM = conteudotributo.vigencia.fim;
                    
                    //db.SaveChanges();
                    
                    tratTributaria.ID = idTratTributario;
                    db.TRATAMENTOSTRIBUTARIOS_TRATAMENTOTRIBUTARIO.Add(tratTributaria);
                    x++;
                    txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString() + " TRATAMENTO: " + conteudotributo.fundamentoLegal.nome;
                    Application.DoEvents();
                    if (idMercadoria == 0)
                    {
                        TRATAMENTOSTRIBUTARIOS_MERCADORIA ultimo_mercadoria = db.TRATAMENTOSTRIBUTARIOS_MERCADORIA.OrderByDescending(e => e.ID).FirstOrDefault();
                        idMercadoria = ultimo_mercadoria == null ? 0 : ultimo_mercadoria.ID;
                    }
                    foreach (var conteudomerc in conteudotributo.mercadorias)
                    {
                        idMercadoria++;
                          TRATAMENTOSTRIBUTARIOS_MERCADORIA mercadoria = new TRATAMENTOSTRIBUTARIOS_MERCADORIA();
                        mercadoria.TRATAMENTOTRIBUTARIOID = idTratTributario;
                        mercadoria.VIGENCIAINICIO = Convert.ToDateTime(conteudomerc.vigencia.inicio);
                        mercadoria.VIGENCIAFIM = Convert.ToDateTime(conteudomerc.vigencia.fim);
                        mercadoria.ID = idMercadoria;

                        db.TRATAMENTOSTRIBUTARIOS_MERCADORIA.Add(mercadoria);
                        
                        

                        txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString() + " MERCADORIA: " + idMercadoria.ToString();
                        Application.DoEvents();
                        x++;

                        if (idAtributo == 0)
                        {
                            TRATAMENTOSTRIBUTARIOS_ATRIBUTO ultimo_atributo = db.TRATAMENTOSTRIBUTARIOS_ATRIBUTO.OrderByDescending(e => e.ID).FirstOrDefault();
                            idAtributo = ultimo_atributo == null ? 0 : ultimo_atributo.ID;
                        }
                        foreach (var conteudoatributo in conteudomerc.atributos)
                        {
                            idAtributo++;
                            TRATAMENTOSTRIBUTARIOS_ATRIBUTO atributo = new TRATAMENTOSTRIBUTARIOS_ATRIBUTO();
                            atributo.MERCADORIAID = idMercadoria;
                            atributo.CODIGO = conteudoatributo.codigo;
                            atributo.DESCRICAOCODIGO = conteudoatributo.descricaoCodigo;
                            atributo.TIPOCODIGO = conteudoatributo.tipoCodigo;
                            atributo.VALOR = conteudoatributo.valor;
                            atributo.DESCRICAOVALOR = conteudoatributo.descricaoValor;
                            atributo.ID = idAtributo;
                            db.TRATAMENTOSTRIBUTARIOS_ATRIBUTO.Add(atributo);
                            if ((x > 1000))
                            {
                                db.SaveChanges();
                                x = 0;
                            }
                            x++;
                            txt.Text = "LENDO TRATAMENTO TRIBUTARIO " + idTTributario.ToString() + " ATRIBUTO MERCADORIA: " + conteudoatributo.valor;
                            Application.DoEvents();
                        }
                    }
                }
                db.SaveChanges();
                progresso.Value = progresso.Value + 1;
                Application.DoEvents();
            }
        }

    }
    public class ImportacaoTratamentoTributario
    {
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Aplica
        {
            public bool indicadorTodosNCMs { get; set; }
            public List<Ncm2> ncms { get; set; }
            public bool indicadorTodosPaises { get; set; }
            public List<Paise> paises { get; set; }
            public List<Bloco> blocos { get; set; }
        }

        public class Atributo
        {
            public string codigo { get; set; }
            public string descricaoCodigo { get; set; }
            public string tipoCodigo { get; set; }
            public string valor { get; set; }
            public string descricaoValor { get; set; }
        }

        public class Bloco
        {
            public int codigo { get; set; }
            public string nome { get; set; }
        }

        public class Excetua
        {
            public List<Ncm2> ncms { get; set; }
            public List<Bloco> blocos { get; set; }
            public List<Paise> paises { get; set; }
        }

        public class FundamentoLegal
        {
            public int codigo { get; set; }
            public string nome { get; set; }
            public string tipo { get; set; }
            public bool obrigatoriedade { get; set; }
        }

        public class Mercadoria
        {
            public List<Atributo> atributos { get; set; }
            public Vigencia vigencia { get; set; }
        }

        public class Ncm
        {
            public Aplica aplica { get; set; }
            public Excetua excetua { get; set; }
        }

        public class Ncm2
        {
            public string codigo { get; set; }
        }

        public class Paise
        {
            public string codigo { get; set; }
            public string nome { get; set; }
        }

        public class PaisesBlocos
        {
            public Aplica aplica { get; set; }
            public Excetua excetua { get; set; }
        }

        public class Regime
        {
            public int codigo { get; set; }
            public string nome { get; set; }
        }

        public class Root
        {
            public string dataGeracao { get; set; }
            public List<TratamentosTributariosImportacao> tratamentosTributariosImportacao { get; set; }
        }

        public class TratamentosTributario
        {
            public Tributo tributo { get; set; }
            public Regime regime { get; set; }
            public FundamentoLegal fundamentoLegal { get; set; }
            public Vigencia vigencia { get; set; }
            public List<Mercadoria> mercadorias { get; set; }
        }

        public class TratamentosTributariosImportacao
        {
            public Ncm ncm { get; set; }
            public PaisesBlocos paisesBlocos { get; set; }
            public List<TratamentosTributario> tratamentosTributarios { get; set; }
        }

        public class Tributo
        {
            public int codigo { get; set; }
            public string nome { get; set; }
        }

        public class Vigencia
        {
            public string inicio { get; set; }
            public string fim { get; set; }
        }
    }
}
