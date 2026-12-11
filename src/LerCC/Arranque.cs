using System;
using Microsoft.Win32;

namespace LerCC;

public static class Arranque
{
    const string Nome = "LerCC";
    const string ChaveArranque = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string ChaveConfiguracao = @"Software\LerCC";

    public static void ConfigurarPrimeiraVez()
    {
        try
        {
            using RegistryKey configuracao = Registry.CurrentUser.CreateSubKey(ChaveConfiguracao);
            if (configuracao.GetValue("Configurado") == null)
            {
                Definir(true);
                configuracao.SetValue("Configurado", 1);
            }
            else if (Ativo())
            {
                Definir(true);
            }
        }
        catch
        {
        }
    }

    public static bool Ativo()
    {
        try
        {
            using RegistryKey chave = Registry.CurrentUser.OpenSubKey(ChaveArranque);
            return chave?.GetValue(Nome) != null;
        }
        catch
        {
            return false;
        }
    }

    public static void Definir(bool ativo)
    {
        try
        {
            using RegistryKey chave = Registry.CurrentUser.CreateSubKey(ChaveArranque);
            if (ativo)
            {
                chave.SetValue(Nome, $"\"{Environment.ProcessPath}\"");
            }
            else
            {
                chave.DeleteValue(Nome, false);
            }
        }
        catch
        {
        }
    }
}
