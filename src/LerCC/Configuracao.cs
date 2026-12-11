using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LerCC;

public sealed class Configuracao
{
    public string PastaLeituras { get; set; } = "Leituras_CC";

    public string Formato { get; set; } = "txt";

    public List<string> Campos { get; set; } = new List<string>
    {
        "nome",
        "numeroDocumento",
        "nif",
        "niss",
        "dataNascimento",
        "nacionalidade",
        "sexo",
        "numeroUtente"
    };

    public bool GuardarFotografia { get; set; } = false;

    public bool Notificacoes { get; set; } = true;

    public int DuracaoNotificacaoMs { get; set; } = 2000;

    [JsonIgnore]
    public static string PastaPrograma => AppContext.BaseDirectory;

    [JsonIgnore]
    public static string Caminho => Path.Combine(PastaPrograma, "config.json");

    [JsonIgnore]
    public string PastaLeiturasCompleta =>
        Path.IsPathRooted(PastaLeituras) ? PastaLeituras : Path.Combine(PastaPrograma, PastaLeituras);

    [JsonIgnore]
    public string ErroAoCarregar { get; private set; }

    static readonly JsonSerializerOptions Opcoes = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static Configuracao Carregar()
    {
        try
        {
            if (!File.Exists(Caminho))
            {
                Configuracao nova = new Configuracao();
                File.WriteAllText(Caminho, JsonSerializer.Serialize(nova, Opcoes));
                return nova;
            }

            Configuracao config = JsonSerializer.Deserialize<Configuracao>(File.ReadAllText(Caminho), Opcoes)
                                  ?? new Configuracao();
            config.Validar();
            return config;
        }
        catch (Exception ex)
        {
            return new Configuracao { ErroAoCarregar = ex.Message };
        }
    }

    void AcrescentarErro(string erro)
    {
        ErroAoCarregar = ErroAoCarregar == null ? erro : ErroAoCarregar + " " + erro;
    }

    void Validar()
    {
        Formato = (Formato ?? "txt").Trim().ToLowerInvariant();
        if (Formato != "txt" && Formato != "json" && Formato != "csv")
        {
            AcrescentarErro($"Formato '{Formato}' desconhecido. A usar 'txt'.");
            Formato = "txt";
        }

        if (string.IsNullOrWhiteSpace(PastaLeituras))
        {
            PastaLeituras = "Leituras_CC";
        }

        if (Campos == null || Campos.Count == 0)
        {
            Campos = new Configuracao().Campos;
        }

        List<string> desconhecidos = Campos.FindAll(c => !CamposCartao.Existe(c));
        if (desconhecidos.Count > 0)
        {
            AcrescentarErro("Campos desconhecidos ignorados: " + string.Join(", ", desconhecidos));
            Campos.RemoveAll(c => !CamposCartao.Existe(c));
        }

        if (DuracaoNotificacaoMs < 500)
        {
            DuracaoNotificacaoMs = 500;
        }
    }
}
