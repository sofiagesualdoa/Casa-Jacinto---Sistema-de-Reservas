using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CasaJacinto
{
    public class FormPantallaInicio : Form
    {
        public FormPantallaInicio()
        {
            Text = "Casa Jacinto - Mar del Plata";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(760, 540);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            var lblTitulo = new Label
            {
                Text = "Casa Jacinto",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 95),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            var lblSubtitulo = new Label
            {
                Text = "Gestión de Alquileres · 2 Departamentos de 2 Ambientes · Mar del Plata (Dic - Mar)",
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(90, 105, 120),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30
            };

            var picCasa = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 10, 20, 10)
            };

            string rutaImagen = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "casa_jacinto.jpg");
            if (File.Exists(rutaImagen))
            {
                picCasa.Image = Image.FromFile(rutaImagen);
            }

            var panelInferior = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 75
            };

            var btnIniciar = new Button
            {
                Text = "Iniciar Sistema",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 58, 95),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(220, 45),
                Cursor = Cursors.Hand
            };
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.Location = new Point((Width - btnIniciar.Width) / 2 - 8, 12);
            btnIniciar.Click += (_, _) =>
            {
                Hide();
                using var sistema = new FormSistema();
                sistema.ShowDialog();
                Close();
            };

            panelInferior.Controls.Add(btnIniciar);

            Controls.Add(picCasa);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Controls.Add(panelInferior);
        }
    }
}
