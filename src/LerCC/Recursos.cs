using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LerCC;

public static class Recursos
{
    public static Icon Icone()
    {
        try
        {
            using Stream recurso = typeof(Recursos).Assembly.GetManifestResourceStream("LerCC.app.ico");
            if (recurso != null)
            {
                return new Icon(recurso, SystemInformation.SmallIconSize);
            }
        }
        catch
        {
        }
        return SystemIcons.Application;
    }
}
