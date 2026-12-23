using System;
using System.Drawing;
using System.Windows.Forms;

namespace CasaJacinto
{
    public class FormSistema : Form
    {
        private readonly Panel _panelContenido;

        public FormSistema()
        {
            Text = "Casa Jacinto - Sistema de Gestión de Alquileres";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 700);
            BackColor = Color.FromArgb(245, 247, 250);

            var panelMenu = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(30, 58, 95),
                Padding = new Padding(12, 8, 12, 8)
            };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            var lblMarca = new Label
            {
                Text = "CASA JACINTO  |",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(4, 9, 16, 0)
            };

            var btnTemporadas = CrearBotonMenu("Temporadas y Calendarios");
            var btnReservas = CrearBotonMenu("Reservas");
            var btnClientes = CrearBotonMenu("Clientes");
            var btnMetricas = CrearBotonMenu("Métricas");
            var btnSalir = CrearBotonMenu("Salir");
            btnSalir.BackColor = Color.FromArgb(165, 55, 55);

            btnTemporadas.Click += (_, _) => AbrirFormulario(new FormTemporadas());
            btnReservas.Click += (_, _) => AbrirFormulario(new FormReservas());
            btnClientes.Click += (_, _) => AbrirFormulario(new FormClientes());
            btnMetricas.Click += (_, _) => AbrirFormulario(new FormMetricas());
            btnSalir.Click += (_, _) => Close();

            flow.Controls.AddRange(new Control[] { lblMarca, btnTemporadas, btnReservas, btnClientes, btnMetricas, btnSalir });
            panelMenu.Controls.Add(flow);

            _panelContenido = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            Controls.Add(_panelContenido);
            Controls.Add(panelMenu);

            AbrirFormulario(new FormTemporadas());
        }

        private static Button CrearBotonMenu(string texto)
        {
            var btn = new Button
            {
                Text = texto,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(45, 82, 128),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Height = 38,
                AutoSize = true,
                Padding = new Padding(12, 0, 12, 0),
                Margin = new Padding(0, 0, 8, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void AbrirFormulario(Form form)
        {
            _panelContenido.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            _panelContenido.Controls.Add(form);
            form.Show();
        }
    }
}
