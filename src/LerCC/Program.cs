using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace LerCC;

static class Program
{
    static NotifyIcon icone;
    static VigilanteLeitores vigilante;

    [STAThread]
    static void Main()
    {
        using Mutex mutex = new Mutex(true, "LerCC_InstanciaUnica", out bool primeiraInstancia);
        if (!primeiraInstancia)
        {
            Notificacao.Mostrar("O leitor já está ativo", Configuracao.Carregar());
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Arranque.ConfigurarPrimeiraVez();
        Configuracao.Carregar();

        icone = new NotifyIcon
        {
            Icon = Recursos.Icone(),
            Text = "Leitor de Cartão de Cidadão",
            ContextMenuStrip = CriarMenu(),
            Visible = true
        };
        icone.ShowBalloonTip(3000, "Leitor de Cartão de Cidadão", "À espera de cartões.", ToolTipIcon.Info);

        vigilante = new VigilanteLeitores();
        vigilante.Iniciar();

        Application.Run();

        vigilante.Parar();
        icone.Dispose();
    }

    static ContextMenuStrip CriarMenu()
    {
        ContextMenuStrip menu = new ContextMenuStrip();

        ToolStripMenuItem itemArranque = new ToolStripMenuItem("Iniciar com o Windows")
        {
            CheckOnClick = true,
            Checked = Arranque.Ativo()
        };
        itemArranque.Click += (s, e) => Arranque.Definir(itemArranque.Checked);
        menu.Items.Add(itemArranque);

        menu.Items.Add("Abrir pasta das leituras", null, (s, e) =>
        {
            string pasta = Configuracao.Carregar().PastaLeiturasCompleta;
            Directory.CreateDirectory(pasta);
            Process.Start("explorer.exe", pasta);
        });

        menu.Items.Add("Abrir configuração", null, (s, e) =>
        {
            Configuracao.Carregar();
            Process.Start("notepad.exe", $"\"{Configuracao.Caminho}\"");
        });

        menu.Items.Add(new ToolStripSeparator());

        menu.Items.Add("Sair", null, (s, e) =>
        {
            icone.Visible = false;
            Application.Exit();
        });

        return menu;
    }
}
