using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using GeradorDocumentos;

// Gera documentos em lote: para cada linha do CSV, preenche o template e grava um arquivo.
Console.OutputEncoding = System.Text.Encoding.UTF8;

var csvPath = Path.Combine("data", "contatos.csv");
var templatePath = Path.Combine("templates", "email.html");
const string saidaDir = "saida";

if (!File.Exists(csvPath))
{
    Console.WriteLine($"[ERRO] CSV não encontrado: {csvPath}");
    return;
}
if (!File.Exists(templatePath))
{
    Console.WriteLine($"[ERRO] Template não encontrado: {templatePath}");
    return;
}

Directory.CreateDirectory(saidaDir);
var template = await File.ReadAllTextAsync(templatePath);

using var reader = new StreamReader(csvPath);
using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
{
    Delimiter = ",",
    HeaderValidated = null,
    MissingFieldFound = null
});

var contatos = csv.GetRecords<Contato>().ToList();
var ptBr = new CultureInfo("pt-BR");
var gerados = 0;

foreach (var c in contatos)
{
    var conteudo = template
        .Replace("{{Nome}}", c.Nome)
        .Replace("{{Empresa}}", c.Empresa)
        .Replace("{{Valor}}", c.Valor.ToString("C", ptBr))
        .Replace("{{Vencimento}}", c.Vencimento.ToString("dd/MM/yyyy"));

    var nomeArquivo = $"{c.Nome.Replace(' ', '_')}.html";
    await File.WriteAllTextAsync(Path.Combine(saidaDir, nomeArquivo), conteudo);

    Console.WriteLine($"Gerado: {nomeArquivo}");
    gerados++;
}

Console.WriteLine($"\nConcluído. {gerados} documento(s) gerado(s) na pasta '{saidaDir}'.");
