using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace LerCC;

public static class Notificacao
{
    public static void Mostrar(string mensagem, Configuracao config)
    {
        if (!config.Notificacoes)
        {
            return;
        }

        Thread thread = new Thread(() =>
        {
            Form janela = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(400, 200),
                BackColor = Color.White,
                TopMost = true,
                ShowInTaskbar = false
            };

            bool temLogo = AplicarLogo(janela);

            Label lblMensagem = new Label
            {
                Text = mensagem.ToUpper(),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = false,
                Size = temLogo ? new Size(380, 45) : new Size(380, 180),
                Location = temLogo ? new Point(10, 135) : new Point(10, 10),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = Color.Black
            };
            janela.Controls.Add(lblMensagem);

            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = config.DuracaoNotificacaoMs };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                janela.Close();
            };
            timer.Start();

            Application.Run(janela);
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
    }

    static bool AplicarLogo(Form janela)
    {
        string caminhoImagem = Path.Combine(Configuracao.PastaPrograma, "logo.png");
        if (!File.Exists(caminhoImagem))
        {
            return false;
        }

        try
        {
            using Image imgOriginal = Image.FromFile(caminhoImagem);
            float escala = System.Math.Min(280f / imgOriginal.Width, 120f / imgOriginal.Height);
            int largura = (int)(imgOriginal.Width * escala);
            int altura = (int)(imgOriginal.Height * escala);

            Bitmap fundo = new Bitmap(400, 200);
            using (Graphics g = Graphics.FromImage(fundo))
            {
                g.Clear(Color.White);
                ImageAttributes atributos = new ImageAttributes();
                atributos.SetColorMatrix(new ColorMatrix { Matrix33 = 0.6f });
                g.DrawImage(imgOriginal,
                    new Rectangle((400 - largura) / 2, 10 + (120 - altura) / 2, largura, altura),
                    0, 0, imgOriginal.Width, imgOriginal.Height,
                    GraphicsUnit.Pixel, atributos);
            }

            janela.BackgroundImage = fundo;
            janela.BackgroundImageLayout = ImageLayout.None;
            return true;
        }
        catch
        {
            return false;
        }
    }
}
