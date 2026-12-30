# GeradorDocumentos — Automação de documentos em C#

> Ferramenta de linha de comando em **C# / .NET 8** que gera documentos (e-mails, cartas, avisos) **em lote**, combinando um **CSV** de dados com um **template** HTML. Um arquivo pronto para cada contato, em segundos.

![.NET](https://img.shields.io/badge/.NET%208-512BD4?logo=dotnet&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![CsvHelper](https://img.shields.io/badge/CsvHelper-CSV-2C3E50)

## 📌 Sobre

Automatiza uma tarefa repetitiva clássica de escritório: pegar uma **planilha de contatos** e gerar um **documento personalizado** para cada um. Em vez de copiar e colar nome, valor e data dezenas de vezes, o programa lê o CSV, substitui os campos no template e salva cada resultado.

Ótima base para automações como **lembretes de cobrança, propostas, contratos ou e-mails personalizados**.

## ⚙️ Como funciona

1. Lê `data/contatos.csv` (nome, empresa, valor, vencimento)
2. Lê o `templates/email.html`, com marcadores `{{Nome}}`, `{{Empresa}}`, `{{Valor}}`, `{{Vencimento}}`
3. Para cada contato, substitui os marcadores e grava um arquivo em `saida/`

Valores são formatados em moeda (R$) e datas no padrão brasileiro automaticamente.

## 🛠️ Stack

.NET 8 · C# · CsvHelper · Templates com substituição de marcadores

## 🚀 Como executar

Pré-requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download)

```bash
dotnet restore
dotnet run
```

Os documentos aparecem na pasta `saida/`.

## 🧩 Como personalizar

- **Trocar os dados:** edite `data/contatos.csv` (ou aponte para o seu arquivo)
- **Trocar o layout:** edite `templates/email.html` — use `{{Nome}}`, `{{Empresa}}`, `{{Valor}}`, `{{Vencimento}}`
- **Novos campos:** adicione a coluna no CSV, a propriedade em `Contato.cs` e o marcador no template

## 👤 Autor

**Edinaldo Silva** — Analista de Sistemas e Desenvolvedor .NET
[GitHub](https://github.com/edinaldo-go-silva)
