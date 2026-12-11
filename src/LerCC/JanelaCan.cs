using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace LerCC;

public static class JanelaCan
{
    public static string Pedir(bool canErrado)
    {
        string resultado = null;

        Thread thread = new Thread(() =>
        {
            Form janela = new Form
            {
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(400, 230),
                BackColor = Color.White,
                TopMost = true,
                MaximizeBox = false,
                MinimizeBox = false,
                Text = "Cartão de Cidadão"
            };

            Label lblMensagem = new Label
            {
                Text = canErrado ? "CAN ERRADO. INTRODUZA O CAN NOVAMENTE" : "INTRODUZA O CAN DO CARTÃO",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = canErrado ? Color.Firebrick : Color.Black,
                AutoSize = false,
                Size = new Size(360, 30),
                Location = new Point(10, 15),
                TextAlign = ContentAlignment.MiddleCenter
            };
            janela.Controls.Add(lblMensagem);

            Label lblAjuda = new Label
            {
                Text = "6 dígitos impressos na frente do cartão",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                AutoSize = false,
                Size = new Size(360, 20),
                Location = new Point(10, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };
            janela.Controls.Add(lblAjuda);

            TextBox txtCan = new TextBox
            {
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                MaxLength = 6,
                TextAlign = HorizontalAlignment.Center,
                Size = new Size(160, 40),
                Location = new Point(110, 72)
            };
            txtCan.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            janela.Controls.Add(txtCan);

            Button btnOk = new Button { Text = "OK", Size = new Size(100, 32), Location = new Point(85, 130) };
            btnOk.Click += (s, e) =>
            {
                if (txtCan.Text.Length == 6)
                {
                    resultado = txtCan.Text;
                    janela.Close();
                }
                else
                {
                    lblMensagem.Text = "O CAN TEM 6 DÍGITOS";
                    lblMensagem.ForeColor = Color.Firebrick;
                }
            };
            janela.Controls.Add(btnOk);

            Button btnCancelar = new Button { Text = "Cancelar", Size = new Size(100, 32), Location = new Point(195, 130) };
            btnCancelar.Click += (s, e) => janela.Close();
            janela.Controls.Add(btnCancelar);

            janela.AcceptButton = btnOk;
            janela.CancelButton = btnCancelar;
            janela.Shown += (s, e) =>
            {
                janela.Activate();
                txtCan.Focus();
            };

            Application.Run(janela);
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        return resultado;
    }
}
