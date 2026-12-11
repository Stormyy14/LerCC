using System;
using System.Collections.Generic;
using pt.portugal.eid;

namespace LerCC;

public static class CamposCartao
{
    public sealed record Campo(string Chave, string Rotulo, Func<PTEID_EId, string> Obter);

    static readonly List<Campo> lista = new List<Campo>
    {
        new Campo("nome", "Nome", d => $"{d.getGivenName()} {d.getSurname()}"),
        new Campo("nomeProprio", "Nome próprio", d => d.getGivenName()),
        new Campo("apelido", "Apelido", d => d.getSurname()),
        new Campo("numeroDocumento", "CC", d => d.getDocumentNumber()),
        new Campo("numeroIdentificacaoCivil", "N.º de identificação civil", d => d.getCivilianIdNumber()),
        new Campo("nif", "NIF", d => d.getTaxNo()),
        new Campo("niss", "NISS", d => d.getSocialSecurityNumber()),
        new Campo("numeroUtente", "Número de utente", d => d.getHealthNumber()),
        new Campo("dataNascimento", "Nascimento", d => d.getDateOfBirth()),
        new Campo("sexo", "Sexo", d => d.getGender()),
        new Campo("altura", "Altura", d => d.getHeight()),
        new Campo("nacionalidade", "Nacionalidade", d => d.getNationality()),
        new Campo("pai", "Pai", d => $"{d.getGivenNameFather()} {d.getSurnameFather()}"),
        new Campo("mae", "Mãe", d => $"{d.getGivenNameMother()} {d.getSurnameMother()}"),
        new Campo("dataEmissao", "Data de emissão", d => d.getValidityBeginDate()),
        new Campo("dataValidade", "Válido até", d => d.getValidityEndDate()),
        new Campo("entidadeEmissora", "Entidade emissora", d => d.getIssuingEntity()),
        new Campo("localPedido", "Local do pedido", d => d.getLocalofRequest()),
        new Campo("tipoDocumento", "Tipo de documento", d => d.getDocumentType()),
        new Campo("pais", "País", d => d.getCountry())
    };

    static readonly Dictionary<string, Campo> porChave = CriarIndice();

    static Dictionary<string, Campo> CriarIndice()
    {
        Dictionary<string, Campo> indice = new Dictionary<string, Campo>(StringComparer.OrdinalIgnoreCase);
        foreach (Campo campo in lista)
        {
            indice[campo.Chave] = campo;
        }
        return indice;
    }

    public static IReadOnlyList<Campo> Todos => lista;

    public static bool Existe(string chave) => chave != null && porChave.ContainsKey(chave);

    public static Campo Obter(string chave) => porChave[chave];
}
