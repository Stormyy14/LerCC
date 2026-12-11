using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace LerCC;

public static class Exportador
{
    static readonly UTF8Encoding Utf8ComBom = new UTF8Encoding(true);

    public static void Guardar(Leitura leitura, Configuracao config)
    {
        string pasta = config.PastaLeiturasCompleta;
        Directory.CreateDirectory(pasta);

        string nomeBase = NomeUnico(pasta, $"leitura_{leitura.Data:ddMMyyyy_HHmmss}");

        switch (config.Formato)
        {
            case "json":
                EscreverAtomico(Path.Combine(pasta, nomeBase + ".json"), Json(leitura), Utf8ComBom);
                break;
            case "csv":
                AcrescentarCsv(pasta, leitura);
                break;
            default:
                EscreverAtomico(Path.Combine(pasta, nomeBase + ".txt"), Texto(leitura), Utf8ComBom);
                break;
        }

        if (leitura.FotografiaPng != null)
        {
            string destino = Path.Combine(pasta, nomeBase + ".png");
            string temporario = destino + ".tmp";
            File.WriteAllBytes(temporario, leitura.FotografiaPng);
            File.Move(temporario, destino, true);
        }
    }

    static string Texto(Leitura leitura)
    {
        StringBuilder texto = new StringBuilder();
        foreach (var (campo, valor) in leitura.Valores)
        {
            texto.AppendLine($"{campo.Rotulo}: {valor}");
        }
        texto.AppendLine();
        texto.AppendLine($"Leitura: {leitura.Data:yyyy-MM-dd HH:mm:ss}");
        return texto.ToString();
    }

    static string Json(Leitura leitura)
    {
        Dictionary<string, string> objeto = new Dictionary<string, string>();
        foreach (var (campo, valor) in leitura.Valores)
        {
            objeto[campo.Chave] = valor;
        }
        objeto["dataLeitura"] = leitura.Data.ToString("yyyy-MM-ddTHH:mm:ss");

        return JsonSerializer.Serialize(objeto, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }

    static void AcrescentarCsv(string pasta, Leitura leitura)
    {
        string ficheiro = Path.Combine(pasta, "leituras.csv");
        string cabecalho = string.Join(";", leitura.Valores.Select(v => v.Key.Chave).Append("dataLeitura"));
        string linha = string.Join(";", leitura.Valores.Select(v => Csv(v.Value)).Append(leitura.Data.ToString("yyyy-MM-dd HH:mm:ss")));

        if (File.Exists(ficheiro))
        {
            string primeiraLinha = File.ReadLines(ficheiro, Encoding.UTF8).FirstOrDefault()?.TrimStart('﻿');
            if (primeiraLinha != cabecalho)
            {
                File.Move(ficheiro, Path.Combine(pasta, $"leituras_ate_{DateTime.Now:yyyyMMdd_HHmmss}.csv"));
            }
        }

        if (!File.Exists(ficheiro))
        {
            File.WriteAllText(ficheiro, cabecalho + Environment.NewLine, Utf8ComBom);
        }

        File.AppendAllText(ficheiro, linha + Environment.NewLine, new UTF8Encoding(false));
    }

    static string Csv(string valor)
    {
        valor ??= "";
        if (valor.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0)
        {
            return "\"" + valor.Replace("\"", "\"\"") + "\"";
        }
        return valor;
    }

    static void EscreverAtomico(string destino, string conteudo, Encoding codificacao)
    {
        string temporario = destino + ".tmp";
        File.WriteAllText(temporario, conteudo, codificacao);
        File.Move(temporario, destino, true);
    }

    static string NomeUnico(string pasta, string nomeBase)
    {
        string nome = nomeBase;
        int n = 2;
        while (Directory.EnumerateFiles(pasta, nome + ".*").Any())
        {
            nome = $"{nomeBase}_{n++}";
        }
        return nome;
    }
}
